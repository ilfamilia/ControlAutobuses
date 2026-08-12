USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - CHOFER

   Incluye:
   1. sp_Chofer_Insertar
   2. sp_Chofer_Actualizar
   3. sp_Chofer_CambiarEstado
   4. sp_Chofer_ObtenerPorId
   5. sp_Chofer_Listar
   6. sp_Chofer_Buscar
   7. sp_Chofer_ListarDisponibles
   8. sp_Chofer_ExisteCedula
   9. sp_Chofer_ExisteNumeroLicencia
   ============================================================ */


/* ============================================================
   1. sp_Chofer_Insertar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_Insertar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_Insertar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_Insertar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_Insertar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_Insertar
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Cedula VARCHAR(11),
    @FechaNacimiento DATE,
    @NumeroLicencia VARCHAR(30),
    @FechaVencimientoLicencia DATE,
    @Telefono VARCHAR(20) = NULL,
    @Direccion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Nombres)), N'') IS NULL
    BEGIN
        THROW 50101, 'Los nombres del chofer son obligatorios.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Apellidos)), N'') IS NULL
    BEGIN
        THROW 50102, 'Los apellidos del chofer son obligatorios.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Cedula)), '') IS NULL
    BEGIN
        THROW 50103, 'La cedula del chofer es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NumeroLicencia)), '') IS NULL
    BEGIN
        THROW 50104, 'El numero de licencia es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar cédula

       La base de datos almacena únicamente los 11 dígitos.
       -------------------------------------------------------- */

    IF LEN(LTRIM(RTRIM(@Cedula))) <> 11
       OR LTRIM(RTRIM(@Cedula)) LIKE '%[^0-9]%'
    BEGIN
        THROW 50105, 'La cedula debe contener exactamente 11 digitos.', 1;
    END;


    /* --------------------------------------------------------
       Validar fecha de nacimiento
       -------------------------------------------------------- */

    IF @FechaNacimiento IS NULL
    BEGIN
        THROW 50106, 'La fecha de nacimiento es obligatoria.', 1;
    END;

    IF @FechaNacimiento > CAST(GETDATE() AS DATE)
    BEGIN
        THROW 50107, 'La fecha de nacimiento no puede ser futura.', 1;
    END;


    /* --------------------------------------------------------
       Validar fecha de vencimiento de licencia

       Una licencia vencida puede existir históricamente.
       La vigencia se comprobará al listar disponibles y
       al crear una asignación.
       -------------------------------------------------------- */

    IF @FechaVencimientoLicencia IS NULL
    BEGIN
        THROW 50108, 'La fecha de vencimiento de la licencia es obligatoria.', 1;
    END;


    /* --------------------------------------------------------
       Validar cédula duplicada
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE Cedula = LTRIM(RTRIM(@Cedula))
    )
    BEGIN
        THROW 50109, 'La cedula ya se encuentra registrada.', 1;
    END;


    /* --------------------------------------------------------
       Validar número de licencia duplicado
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE NumeroLicencia = LTRIM(RTRIM(@NumeroLicencia))
    )
    BEGIN
        THROW 50110, 'El numero de licencia ya se encuentra registrado.', 1;
    END;


    /* --------------------------------------------------------
       Insertar
       -------------------------------------------------------- */

    INSERT INTO dbo.Chofer
    (
        Nombres,
        Apellidos,
        Cedula,
        FechaNacimiento,
        NumeroLicencia,
        FechaVencimientoLicencia,
        Telefono,
        Direccion
    )
    VALUES
    (
        LTRIM(RTRIM(@Nombres)),
        LTRIM(RTRIM(@Apellidos)),
        LTRIM(RTRIM(@Cedula)),
        @FechaNacimiento,
        LTRIM(RTRIM(@NumeroLicencia)),
        @FechaVencimientoLicencia,
        NULLIF(LTRIM(RTRIM(@Telefono)), ''),
        NULLIF(LTRIM(RTRIM(@Direccion)), N'')
    );


    /* --------------------------------------------------------
       Retornar Id generado
       -------------------------------------------------------- */

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdChofer;
END;
GO



/* ============================================================
   2. sp_Chofer_Actualizar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_Actualizar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_Actualizar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_Actualizar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_Actualizar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_Actualizar
    @IdChofer INT,
    @Nombres NVARCHAR(80),
    @Apellidos NVARCHAR(80),
    @Cedula VARCHAR(11),
    @FechaNacimiento DATE,
    @NumeroLicencia VARCHAR(30),
    @FechaVencimientoLicencia DATE,
    @Telefono VARCHAR(20) = NULL,
    @Direccion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE IdChofer = @IdChofer
    )
    BEGIN
        THROW 50111, 'El chofer especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Nombres)), N'') IS NULL
    BEGIN
        THROW 50112, 'Los nombres del chofer son obligatorios.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Apellidos)), N'') IS NULL
    BEGIN
        THROW 50113, 'Los apellidos del chofer son obligatorios.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Cedula)), '') IS NULL
    BEGIN
        THROW 50114, 'La cedula del chofer es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NumeroLicencia)), '') IS NULL
    BEGIN
        THROW 50115, 'El numero de licencia es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar cédula
       -------------------------------------------------------- */

    IF LEN(LTRIM(RTRIM(@Cedula))) <> 11
       OR LTRIM(RTRIM(@Cedula)) LIKE '%[^0-9]%'
    BEGIN
        THROW 50116, 'La cedula debe contener exactamente 11 digitos.', 1;
    END;


    /* --------------------------------------------------------
       Validar fechas
       -------------------------------------------------------- */

    IF @FechaNacimiento IS NULL
    BEGIN
        THROW 50117, 'La fecha de nacimiento es obligatoria.', 1;
    END;

    IF @FechaNacimiento > CAST(GETDATE() AS DATE)
    BEGIN
        THROW 50118, 'La fecha de nacimiento no puede ser futura.', 1;
    END;

    IF @FechaVencimientoLicencia IS NULL
    BEGIN
        THROW 50119, 'La fecha de vencimiento de la licencia es obligatoria.', 1;
    END;


    /* --------------------------------------------------------
       Validar cédula duplicada en otro chofer
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE Cedula = LTRIM(RTRIM(@Cedula))
          AND IdChofer <> @IdChofer
    )
    BEGIN
        THROW 50120, 'La cedula ya pertenece a otro chofer.', 1;
    END;


    /* --------------------------------------------------------
       Validar licencia duplicada en otro chofer
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE NumeroLicencia = LTRIM(RTRIM(@NumeroLicencia))
          AND IdChofer <> @IdChofer
    )
    BEGIN
        THROW 50121, 'El numero de licencia ya pertenece a otro chofer.', 1;
    END;


    /* --------------------------------------------------------
       Actualizar
       -------------------------------------------------------- */

    UPDATE dbo.Chofer
    SET
        Nombres = LTRIM(RTRIM(@Nombres)),
        Apellidos = LTRIM(RTRIM(@Apellidos)),
        Cedula = LTRIM(RTRIM(@Cedula)),
        FechaNacimiento = @FechaNacimiento,
        NumeroLicencia = LTRIM(RTRIM(@NumeroLicencia)),
        FechaVencimientoLicencia = @FechaVencimientoLicencia,
        Telefono = NULLIF(LTRIM(RTRIM(@Telefono)), ''),
        Direccion = NULLIF(LTRIM(RTRIM(@Direccion)), N''),
        FechaModificacion = SYSDATETIME()
    WHERE IdChofer = @IdChofer;
END;
GO



/* ============================================================
   3. sp_Chofer_CambiarEstado
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_CambiarEstado', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_CambiarEstado
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_CambiarEstado creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_CambiarEstado ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_CambiarEstado
    @IdChofer INT,
    @EstaActivo BIT
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Chofer
        WHERE IdChofer = @IdChofer
    )
    BEGIN
        THROW 50122, 'El chofer especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       No permitir desactivar un chofer que tenga
       una asignación activa.
       -------------------------------------------------------- */

    IF @EstaActivo = 0
       AND EXISTS
       (
           SELECT 1
           FROM dbo.Asignacion
           WHERE IdChofer = @IdChofer
             AND Estado = 'Activa'
       )
    BEGIN
        THROW 50123,
              'No se puede desactivar el chofer porque tiene una asignacion activa.',
              1;
    END;


    /* --------------------------------------------------------
       Actualizar estado lógico
       -------------------------------------------------------- */

    UPDATE dbo.Chofer
    SET
        EstaActivo = @EstaActivo,
        FechaModificacion = SYSDATETIME()
    WHERE IdChofer = @IdChofer;
END;
GO



/* ============================================================
   4. sp_Chofer_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_ObtenerPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_ObtenerPorId
    @IdChofer INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdChofer,
        Nombres,
        Apellidos,
        Cedula,
        FechaNacimiento,
        NumeroLicencia,
        FechaVencimientoLicencia,
        Telefono,
        Direccion,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Chofer
    WHERE IdChofer = @IdChofer;
END;
GO



/* ============================================================
   5. sp_Chofer_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdChofer,
        Nombres,
        Apellidos,
        Cedula,
        FechaNacimiento,
        NumeroLicencia,
        FechaVencimientoLicencia,
        Telefono,
        Direccion,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Chofer
    ORDER BY
        Apellidos ASC,
        Nombres ASC;
END;
GO



/* ============================================================
   6. sp_Chofer_Buscar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_Buscar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_Buscar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_Buscar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_Buscar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_Buscar
    @Busqueda NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @Texto NVARCHAR(100);

    SET @Texto = LTRIM(RTRIM(ISNULL(@Busqueda, N'')));


    /* --------------------------------------------------------
       Si la búsqueda está vacía, retorna todos los choferes.
       -------------------------------------------------------- */

    SELECT
        IdChofer,
        Nombres,
        Apellidos,
        Cedula,
        FechaNacimiento,
        NumeroLicencia,
        FechaVencimientoLicencia,
        Telefono,
        Direccion,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Chofer
    WHERE
        @Texto = N''
        OR Nombres LIKE N'%' + @Texto + N'%'
        OR Apellidos LIKE N'%' + @Texto + N'%'
        OR (Nombres + N' ' + Apellidos) LIKE N'%' + @Texto + N'%'
        OR Cedula LIKE '%' + @Texto + '%'
        OR NumeroLicencia LIKE '%' + @Texto + '%'
    ORDER BY
        Apellidos ASC,
        Nombres ASC;
END;
GO



/* ============================================================
   7. sp_Chofer_ListarDisponibles

   Un chofer está disponible cuando:

   - EstaActivo = 1
   - Su licencia no está vencida
   - No tiene una asignación activa
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_ListarDisponibles', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_ListarDisponibles
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_ListarDisponibles creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_ListarDisponibles ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_ListarDisponibles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        C.IdChofer,
        C.Nombres,
        C.Apellidos,
        C.Cedula,
        C.NumeroLicencia,
        C.FechaVencimientoLicencia
    FROM dbo.Chofer AS C
    WHERE
        C.EstaActivo = 1

        AND C.FechaVencimientoLicencia >= CAST(GETDATE() AS DATE)

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion AS A
            WHERE A.IdChofer = C.IdChofer
              AND A.Estado = 'Activa'
        )

    ORDER BY
        C.Apellidos ASC,
        C.Nombres ASC;
END;
GO



/* ============================================================
   8. sp_Chofer_ExisteCedula

   @IdChoferExcluir:
   - NULL al crear.
   - Id del chofer actual al editar.

   Retorna:
   Existe = 1  → la cédula ya está utilizada.
   Existe = 0  → la cédula está disponible.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_ExisteCedula', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_ExisteCedula
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_ExisteCedula creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_ExisteCedula ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_ExisteCedula
    @Cedula VARCHAR(11),
    @IdChoferExcluir INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST
        (
            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Chofer
                    WHERE Cedula = LTRIM(RTRIM(@Cedula))
                      AND
                      (
                          @IdChoferExcluir IS NULL
                          OR IdChofer <> @IdChoferExcluir
                      )
                )
                THEN 1
                ELSE 0
            END
            AS BIT
        ) AS Existe;
END;
GO



/* ============================================================
   9. sp_Chofer_ExisteNumeroLicencia

   @IdChoferExcluir:
   - NULL al crear.
   - Id del chofer actual al editar.

   Retorna:
   Existe = 1  → licencia utilizada.
   Existe = 0  → licencia disponible.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Chofer_ExisteNumeroLicencia', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Chofer_ExisteNumeroLicencia
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Chofer_ExisteNumeroLicencia creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Chofer_ExisteNumeroLicencia ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Chofer_ExisteNumeroLicencia
    @NumeroLicencia VARCHAR(30),
    @IdChoferExcluir INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CAST
        (
            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Chofer
                    WHERE NumeroLicencia = LTRIM(RTRIM(@NumeroLicencia))
                      AND
                      (
                          @IdChoferExcluir IS NULL
                          OR IdChofer <> @IdChoferExcluir
                      )
                )
                THEN 1
                ELSE 0
            END
            AS BIT
        ) AS Existe;
END;
GO



/* ============================================================
   VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de Chofer procesados correctamente.';
PRINT '============================================================';
GO