USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - ASIGNACION

   Incluye:
   1.  sp_Asignacion_Insertar
   2.  sp_Asignacion_ObtenerPorId
   3.  sp_Asignacion_Listar
   4.  sp_Asignacion_ListarActivas
   5.  sp_Asignacion_ListarPorChofer
   6.  sp_Asignacion_ListarPorAutobus
   7.  sp_Asignacion_ListarPorRuta
   8.  sp_Asignacion_Finalizar
   9.  sp_Asignacion_Cancelar
   10. sp_Asignacion_ValidarDisponibilidad
   ============================================================ */


/* ============================================================
   1. sp_Asignacion_Insertar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_Insertar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_Insertar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_Insertar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_Insertar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_Insertar
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT,
    @IdUsuario INT,
    @Observaciones NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdAsignacion INT;

    BEGIN TRY

        BEGIN TRANSACTION;


        /* ----------------------------------------------------
           Validar usuario

           UPDLOCK + HOLDLOCK mantiene protegidos los registros
           durante la transacción.
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Usuario WITH (UPDLOCK, HOLDLOCK)
            WHERE IdUsuario = @IdUsuario
              AND EstaActivo = 1
        )
        BEGIN
            THROW 50401,
                  'El usuario especificado no existe o se encuentra inactivo.',
                  1;
        END;


        /* ----------------------------------------------------
           Validar chofer
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Chofer WITH (UPDLOCK, HOLDLOCK)
            WHERE IdChofer = @IdChofer
        )
        BEGIN
            THROW 50402, 'El chofer especificado no existe.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Chofer WITH (UPDLOCK, HOLDLOCK)
            WHERE IdChofer = @IdChofer
              AND EstaActivo = 1
        )
        BEGIN
            THROW 50403, 'El chofer se encuentra inactivo.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Chofer WITH (UPDLOCK, HOLDLOCK)
            WHERE IdChofer = @IdChofer
              AND FechaVencimientoLicencia >= CAST(GETDATE() AS DATE)
        )
        BEGIN
            THROW 50404,
                  'El chofer no puede ser asignado porque su licencia esta vencida.',
                  1;
        END;


        /* ----------------------------------------------------
           Validar autobús
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Autobus WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAutobus = @IdAutobus
        )
        BEGIN
            THROW 50405, 'El autobus especificado no existe.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Autobus WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAutobus = @IdAutobus
              AND EstaActivo = 1
        )
        BEGIN
            THROW 50406, 'El autobus se encuentra inactivo.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Autobus WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAutobus = @IdAutobus
              AND Estado = 'Disponible'
        )
        BEGIN
            THROW 50407,
                  'El autobus no se encuentra disponible operativamente.',
                  1;
        END;


        /* ----------------------------------------------------
           Validar ruta
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ruta WITH (UPDLOCK, HOLDLOCK)
            WHERE IdRuta = @IdRuta
        )
        BEGIN
            THROW 50408, 'La ruta especificada no existe.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ruta WITH (UPDLOCK, HOLDLOCK)
            WHERE IdRuta = @IdRuta
              AND EstaActiva = 1
        )
        BEGIN
            THROW 50409, 'La ruta se encuentra inactiva.', 1;
        END;


        /* ----------------------------------------------------
           Validar asignaciones activas

           Los índices únicos filtrados constituyen una segunda
           barrera de protección además de estas validaciones.
           ---------------------------------------------------- */

        IF EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdChofer = @IdChofer
              AND Estado = 'Activa'
        )
        BEGIN
            THROW 50410,
                  'El chofer ya tiene una asignacion activa.',
                  1;
        END;


        IF EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAutobus = @IdAutobus
              AND Estado = 'Activa'
        )
        BEGIN
            THROW 50411,
                  'El autobus ya tiene una asignacion activa.',
                  1;
        END;


        IF EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdRuta = @IdRuta
              AND Estado = 'Activa'
        )
        BEGIN
            THROW 50412,
                  'La ruta ya tiene una asignacion activa.',
                  1;
        END;


        /* ----------------------------------------------------
           Crear asignación
           ---------------------------------------------------- */

        INSERT INTO dbo.Asignacion
        (
            IdChofer,
            IdAutobus,
            IdRuta,
            IdUsuario,
            FechaHoraInicio,
            Observaciones
        )
        VALUES
        (
            @IdChofer,
            @IdAutobus,
            @IdRuta,
            @IdUsuario,
            SYSDATETIME(),
            NULLIF(LTRIM(RTRIM(@Observaciones)), N'')
        );


        SET @IdAsignacion = CAST(SCOPE_IDENTITY() AS INT);


        /* ----------------------------------------------------
           Registrar nacimiento de la asignación en historial
           ---------------------------------------------------- */

        INSERT INTO dbo.HistorialAsignacion
        (
            IdAsignacion,
            IdUsuario,
            EstadoAnterior,
            EstadoNuevo,
            Observacion
        )
        VALUES
        (
            @IdAsignacion,
            @IdUsuario,
            NULL,
            'Activa',
            N'Asignacion creada.'
        );


        COMMIT TRANSACTION;


        /* ----------------------------------------------------
           Retornar Id generado
           ---------------------------------------------------- */

        SELECT @IdAsignacion AS IdAsignacion;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;

    END CATCH;
END;
GO



/* ============================================================
   2. sp_Asignacion_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ObtenerPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ObtenerPorId
    @IdAsignacion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,
        C.Cedula AS CedulaChofer,
        C.NumeroLicencia,

        A.IdAutobus,
        B.Marca AS MarcaAutobus,
        B.Modelo AS ModeloAutobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,
        R.Origen,
        R.Destino,

        A.IdUsuario,
        U.NombreUsuario,
        U.NombreCompleto AS NombreUsuarioCompleto,

        A.FechaHoraInicio,
        A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    WHERE A.IdAsignacion = @IdAsignacion;
END;
GO



/* ============================================================
   3. sp_Asignacion_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,

        A.IdUsuario,
        U.NombreUsuario,

        A.FechaHoraInicio,
        A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    ORDER BY
        A.FechaCreacion DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   4. sp_Asignacion_ListarActivas
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ListarActivas', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ListarActivas
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ListarActivas creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ListarActivas ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ListarActivas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,

        A.IdUsuario,
        U.NombreUsuario,

        A.FechaHoraInicio,
		A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    WHERE A.Estado = 'Activa'

    ORDER BY
        A.FechaHoraInicio DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   5. sp_Asignacion_ListarPorChofer
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ListarPorChofer', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ListarPorChofer
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ListarPorChofer creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ListarPorChofer ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ListarPorChofer
    @IdChofer INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,
		A.IdUsuario,
        U.NombreUsuario,

        A.FechaHoraInicio,
        A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    WHERE A.IdChofer = @IdChofer

    ORDER BY
        A.FechaCreacion DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   6. sp_Asignacion_ListarPorAutobus
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ListarPorAutobus', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ListarPorAutobus
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ListarPorAutobus creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ListarPorAutobus ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ListarPorAutobus
    @IdAutobus INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,
		A.IdUsuario,
        U.NombreUsuario,

        A.FechaHoraInicio,
        A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    WHERE A.IdAutobus = @IdAutobus

    ORDER BY
        A.FechaCreacion DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   7. sp_Asignacion_ListarPorRuta
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ListarPorRuta', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ListarPorRuta
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ListarPorRuta creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ListarPorRuta ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ListarPorRuta
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAsignacion,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,
        B.Placa AS PlacaAutobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,
		A.IdUsuario,
        U.NombreUsuario,

        A.FechaHoraInicio,
        A.FechaHoraFin,
        A.Estado,
        A.Observaciones,
        A.FechaCreacion

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = A.IdUsuario

    WHERE A.IdRuta = @IdRuta

    ORDER BY
        A.FechaCreacion DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   8. sp_Asignacion_Finalizar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_Finalizar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_Finalizar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_Finalizar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_Finalizar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_Finalizar
    @IdAsignacion INT,
    @IdUsuario INT,
    @Observacion NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @FechaFin DATETIME2(0);

    SET @FechaFin = SYSDATETIME();


    BEGIN TRY

        BEGIN TRANSACTION;


        /* ----------------------------------------------------
           Validar usuario
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Usuario WITH (UPDLOCK, HOLDLOCK)
            WHERE IdUsuario = @IdUsuario
              AND EstaActivo = 1
        )
        BEGIN
            THROW 50413,
                  'El usuario especificado no existe o se encuentra inactivo.',
                  1;
        END;


        /* ----------------------------------------------------
           Validar asignación
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAsignacion = @IdAsignacion
        )
        BEGIN
            THROW 50414, 'La asignacion especificada no existe.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAsignacion = @IdAsignacion
              AND Estado = 'Activa'
        )
        BEGIN
            THROW 50415,
                  'Solo una asignacion activa puede ser finalizada.',
                  1;
        END;


        /* ----------------------------------------------------
           Finalizar asignación
           ---------------------------------------------------- */

        UPDATE dbo.Asignacion
        SET
            Estado = 'Finalizada',
            FechaHoraFin = @FechaFin
        WHERE IdAsignacion = @IdAsignacion;


        /* ----------------------------------------------------
           Registrar historial
           ---------------------------------------------------- */

        INSERT INTO dbo.HistorialAsignacion
        (
            IdAsignacion,
            IdUsuario,
            EstadoAnterior,
            EstadoNuevo,
            Observacion
        )
        VALUES
        (
            @IdAsignacion,
            @IdUsuario,
            'Activa',
            'Finalizada',
            NULLIF(LTRIM(RTRIM(@Observacion)), N'')
        );


        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;

    END CATCH;
END;
GO



/* ============================================================
   9. sp_Asignacion_Cancelar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_Cancelar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_Cancelar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_Cancelar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_Cancelar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_Cancelar
    @IdAsignacion INT,
    @IdUsuario INT,
    @Observacion NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @FechaFin DATETIME2(0);

    SET @FechaFin = SYSDATETIME();


    /* --------------------------------------------------------
       Cancelar requiere motivo
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Observacion)), N'') IS NULL
    BEGIN
        THROW 50416,
              'Debe especificar el motivo de cancelacion de la asignacion.',
              1;
    END;


    BEGIN TRY

        BEGIN TRANSACTION;


        /* ----------------------------------------------------
           Validar usuario
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Usuario WITH (UPDLOCK, HOLDLOCK)
            WHERE IdUsuario = @IdUsuario
              AND EstaActivo = 1
        )
        BEGIN
            THROW 50417,
                  'El usuario especificado no existe o se encuentra inactivo.',
                  1;
        END;


        /* ----------------------------------------------------
           Validar asignación
           ---------------------------------------------------- */

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAsignacion = @IdAsignacion
        )
        BEGIN
            THROW 50418, 'La asignacion especificada no existe.', 1;
        END;


        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion WITH (UPDLOCK, HOLDLOCK)
            WHERE IdAsignacion = @IdAsignacion
              AND Estado = 'Activa'
        )
        BEGIN
            THROW 50419,
                  'Solo una asignacion activa puede ser cancelada.',
                  1;
        END;


        /* ----------------------------------------------------
           Cancelar asignación
           ---------------------------------------------------- */

        UPDATE dbo.Asignacion
        SET
            Estado = 'Cancelada',
            FechaHoraFin = @FechaFin
        WHERE IdAsignacion = @IdAsignacion;


        /* ----------------------------------------------------
           Registrar historial
           ---------------------------------------------------- */

        INSERT INTO dbo.HistorialAsignacion
        (
            IdAsignacion,
            IdUsuario,
            EstadoAnterior,
            EstadoNuevo,
            Observacion
        )
        VALUES
        (
            @IdAsignacion,
            @IdUsuario,
            'Activa',
            'Cancelada',
            LTRIM(RTRIM(@Observacion))
        );


        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;

    END CATCH;
END;
GO



/* ============================================================
   10. sp_Asignacion_ValidarDisponibilidad

   Retorna:
   - ChoferDisponible
   - AutobusDisponible
   - RutaDisponible
   - Disponible

   IMPORTANTE:
   Este procedimiento ayuda a la aplicación, pero NO reemplaza
   las validaciones transaccionales de sp_Asignacion_Insertar.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Asignacion_ValidarDisponibilidad', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Asignacion_ValidarDisponibilidad
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Asignacion_ValidarDisponibilidad creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Asignacion_ValidarDisponibilidad ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Asignacion_ValidarDisponibilidad
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @ChoferDisponible BIT = 0;
    DECLARE @AutobusDisponible BIT = 0;
    DECLARE @RutaDisponible BIT = 0;


    /* --------------------------------------------------------
       Chofer disponible
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Chofer AS C
        WHERE
            C.IdChofer = @IdChofer
            AND C.EstaActivo = 1
            AND C.FechaVencimientoLicencia >= CAST(GETDATE() AS DATE)

            AND NOT EXISTS
            (
                SELECT 1
                FROM dbo.Asignacion AS A
                WHERE A.IdChofer = C.IdChofer
                  AND A.Estado = 'Activa'
            )
    )
    BEGIN
        SET @ChoferDisponible = 1;
    END;


    /* --------------------------------------------------------
       Autobús disponible
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Autobus AS B
        WHERE
            B.IdAutobus = @IdAutobus
            AND B.EstaActivo = 1
            AND B.Estado = 'Disponible'

            AND NOT EXISTS
            (
                SELECT 1
                FROM dbo.Asignacion AS A
                WHERE A.IdAutobus = B.IdAutobus
                  AND A.Estado = 'Activa'
            )
    )
    BEGIN
        SET @AutobusDisponible = 1;
    END;


    /* --------------------------------------------------------
       Ruta disponible
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Ruta AS R
        WHERE
            R.IdRuta = @IdRuta
            AND R.EstaActiva = 1

            AND NOT EXISTS
            (
                SELECT 1
                FROM dbo.Asignacion AS A
                WHERE A.IdRuta = R.IdRuta
                  AND A.Estado = 'Activa'
            )
    )
    BEGIN
        SET @RutaDisponible = 1;
    END;


    /* --------------------------------------------------------
       Resultado
       -------------------------------------------------------- */

    SELECT
        @ChoferDisponible AS ChoferDisponible,
        @AutobusDisponible AS AutobusDisponible,
        @RutaDisponible AS RutaDisponible,

        CAST
        (
            CASE
                WHEN @ChoferDisponible = 1
                 AND @AutobusDisponible = 1
                 AND @RutaDisponible = 1
                THEN 1
                ELSE 0
            END
            AS BIT
        ) AS Disponible;
END;
GO



/* ============================================================
   VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de Asignacion procesados correctamente.';
PRINT '============================================================';
GO