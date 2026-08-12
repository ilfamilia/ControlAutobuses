USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - AUTOBUS

   Incluye:
   1. sp_Autobus_Insertar
   2. sp_Autobus_Actualizar
   3. sp_Autobus_CambiarEstadoOperativo
   4. sp_Autobus_CambiarEstadoActivo
   5. sp_Autobus_ObtenerPorId
   6. sp_Autobus_Listar
   7. sp_Autobus_Buscar
   8. sp_Autobus_ListarDisponibles
   9. sp_Autobus_ExistePlaca
   10. sp_Autobus_ExisteNumeroChasis
   ============================================================ */


/* ============================================================
   1. sp_Autobus_Insertar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_Insertar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_Insertar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_Insertar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_Insertar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_Insertar
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa VARCHAR(15),
    @Color NVARCHAR(30),
    @Anio SMALLINT,
    @NumeroChasis VARCHAR(50),
    @CapacidadPasajeros SMALLINT,
    @FechaAdquisicion DATE = NULL,
    @Kilometraje DECIMAL(10,1) = 0,
    @Estado VARCHAR(20) = 'Disponible'
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Marca)), N'') IS NULL
    BEGIN
        THROW 50201, 'La marca del autobus es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Modelo)), N'') IS NULL
    BEGIN
        THROW 50202, 'El modelo del autobus es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Placa)), '') IS NULL
    BEGIN
        THROW 50203, 'La placa del autobus es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Color)), N'') IS NULL
    BEGIN
        THROW 50204, 'El color del autobus es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NumeroChasis)), '') IS NULL
    BEGIN
        THROW 50205, 'El numero de chasis es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar año
       -------------------------------------------------------- */

    IF @Anio IS NULL
    BEGIN
        THROW 50206, 'El año del autobus es obligatorio.', 1;
    END;

    IF @Anio < 1900
       OR @Anio > YEAR(GETDATE()) + 1
    BEGIN
        THROW 50207, 'El año del autobus no es valido.', 1;
    END;


    /* --------------------------------------------------------
       Validar capacidad
       -------------------------------------------------------- */

    IF @CapacidadPasajeros IS NULL
       OR @CapacidadPasajeros <= 0
    BEGIN
        THROW 50208, 'La capacidad de pasajeros debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar kilometraje
       -------------------------------------------------------- */

    IF @Kilometraje IS NULL
       OR @Kilometraje < 0
    BEGIN
        THROW 50209, 'El kilometraje no puede ser negativo.', 1;
    END;


    /* --------------------------------------------------------
       Validar estado operativo
       -------------------------------------------------------- */

    SET @Estado = LTRIM(RTRIM(@Estado));

    IF @Estado IS NULL
       OR @Estado NOT IN
       (
           'Disponible',
           'Mantenimiento',
           'FueraDeServicio'
       )
    BEGIN
        THROW 50210, 'El estado operativo del autobus no es valido.', 1;
    END;


    /* --------------------------------------------------------
       Validar placa duplicada
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE Placa = LTRIM(RTRIM(@Placa))
    )
    BEGIN
        THROW 50211, 'La placa ya se encuentra registrada.', 1;
    END;


    /* --------------------------------------------------------
       Validar número de chasis duplicado
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE NumeroChasis = LTRIM(RTRIM(@NumeroChasis))
    )
    BEGIN
        THROW 50212, 'El numero de chasis ya se encuentra registrado.', 1;
    END;


    /* --------------------------------------------------------
       Insertar
       -------------------------------------------------------- */

    INSERT INTO dbo.Autobus
    (
        Marca,
        Modelo,
        Placa,
        Color,
        Anio,
        NumeroChasis,
        CapacidadPasajeros,
        FechaAdquisicion,
        Kilometraje,
        Estado
    )
    VALUES
    (
        LTRIM(RTRIM(@Marca)),
        LTRIM(RTRIM(@Modelo)),
        LTRIM(RTRIM(@Placa)),
        LTRIM(RTRIM(@Color)),
        @Anio,
        LTRIM(RTRIM(@NumeroChasis)),
        @CapacidadPasajeros,
        @FechaAdquisicion,
        @Kilometraje,
        @Estado
    );


    /* --------------------------------------------------------
       Retornar Id generado
       -------------------------------------------------------- */

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdAutobus;
END;
GO



/* ============================================================
   2. sp_Autobus_Actualizar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_Actualizar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_Actualizar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_Actualizar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_Actualizar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_Actualizar
    @IdAutobus INT,
    @Marca NVARCHAR(50),
    @Modelo NVARCHAR(50),
    @Placa VARCHAR(15),
    @Color NVARCHAR(30),
    @Anio SMALLINT,
    @NumeroChasis VARCHAR(50),
    @CapacidadPasajeros SMALLINT,
    @FechaAdquisicion DATE = NULL,
    @Kilometraje DECIMAL(10,1),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE IdAutobus = @IdAutobus
    )
    BEGIN
        THROW 50213, 'El autobus especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Marca)), N'') IS NULL
    BEGIN
        THROW 50214, 'La marca del autobus es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Modelo)), N'') IS NULL
    BEGIN
        THROW 50215, 'El modelo del autobus es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Placa)), '') IS NULL
    BEGIN
        THROW 50216, 'La placa del autobus es obligatoria.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Color)), N'') IS NULL
    BEGIN
        THROW 50217, 'El color del autobus es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NumeroChasis)), '') IS NULL
    BEGIN
        THROW 50218, 'El numero de chasis es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar año
       -------------------------------------------------------- */

    IF @Anio IS NULL
       OR @Anio < 1900
       OR @Anio > YEAR(GETDATE()) + 1
    BEGIN
        THROW 50219, 'El año del autobus no es valido.', 1;
    END;


    /* --------------------------------------------------------
       Validar capacidad
       -------------------------------------------------------- */

    IF @CapacidadPasajeros IS NULL
       OR @CapacidadPasajeros <= 0
    BEGIN
        THROW 50220, 'La capacidad de pasajeros debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar kilometraje
       -------------------------------------------------------- */

    IF @Kilometraje IS NULL
       OR @Kilometraje < 0
    BEGIN
        THROW 50221, 'El kilometraje no puede ser negativo.', 1;
    END;


    /* --------------------------------------------------------
       Validar estado operativo
       -------------------------------------------------------- */

    SET @Estado = LTRIM(RTRIM(@Estado));

    IF @Estado IS NULL
       OR @Estado NOT IN
       (
           'Disponible',
           'Mantenimiento',
           'FueraDeServicio'
       )
    BEGIN
        THROW 50222, 'El estado operativo del autobus no es valido.', 1;
    END;


    /* --------------------------------------------------------
       No permitir que un autobús con una asignación activa
       pase a Mantenimiento o FueraDeServicio.
       -------------------------------------------------------- */

    IF @Estado <> 'Disponible'
       AND EXISTS
       (
           SELECT 1
           FROM dbo.Asignacion
           WHERE IdAutobus = @IdAutobus
             AND Estado = 'Activa'
       )
    BEGIN
        THROW 50223,
              'No se puede cambiar el estado operativo porque el autobus tiene una asignacion activa.',
              1;
    END;


    /* --------------------------------------------------------
       Validar placa duplicada
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE Placa = LTRIM(RTRIM(@Placa))
          AND IdAutobus <> @IdAutobus
    )
    BEGIN
        THROW 50224, 'La placa ya pertenece a otro autobus.', 1;
    END;


    /* --------------------------------------------------------
       Validar número de chasis duplicado
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE NumeroChasis = LTRIM(RTRIM(@NumeroChasis))
          AND IdAutobus <> @IdAutobus
    )
    BEGIN
        THROW 50225, 'El numero de chasis ya pertenece a otro autobus.', 1;
    END;


    /* --------------------------------------------------------
       Actualizar
       -------------------------------------------------------- */

    UPDATE dbo.Autobus
    SET
        Marca = LTRIM(RTRIM(@Marca)),
        Modelo = LTRIM(RTRIM(@Modelo)),
        Placa = LTRIM(RTRIM(@Placa)),
        Color = LTRIM(RTRIM(@Color)),
        Anio = @Anio,
        NumeroChasis = LTRIM(RTRIM(@NumeroChasis)),
        CapacidadPasajeros = @CapacidadPasajeros,
        FechaAdquisicion = @FechaAdquisicion,
        Kilometraje = @Kilometraje,
        Estado = @Estado,
        FechaModificacion = SYSDATETIME()
    WHERE IdAutobus = @IdAutobus;
END;
GO



/* ============================================================
   3. sp_Autobus_CambiarEstadoOperativo
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_CambiarEstadoOperativo', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_CambiarEstadoOperativo
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_CambiarEstadoOperativo creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_CambiarEstadoOperativo ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_CambiarEstadoOperativo
    @IdAutobus INT,
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Autobus
        WHERE IdAutobus = @IdAutobus
    )
    BEGIN
        THROW 50226, 'El autobus especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Validar estado
       -------------------------------------------------------- */

    SET @Estado = LTRIM(RTRIM(@Estado));

    IF @Estado IS NULL
       OR @Estado NOT IN
       (
           'Disponible',
           'Mantenimiento',
           'FueraDeServicio'
       )
    BEGIN
        THROW 50227, 'El estado operativo especificado no es valido.', 1;
    END;


    /* --------------------------------------------------------
       Si tiene asignación activa únicamente puede conservar
       el estado Disponible.
       -------------------------------------------------------- */

    IF @Estado <> 'Disponible'
       AND EXISTS
       (
           SELECT 1
           FROM dbo.Asignacion
           WHERE IdAutobus = @IdAutobus
             AND Estado = 'Activa'
       )
    BEGIN
        THROW 50228,
              'No se puede cambiar el estado operativo porque el autobus tiene una asignacion activa.',
              1;
    END;


    /* --------------------------------------------------------
       Actualizar estado operativo
       -------------------------------------------------------- */

    UPDATE dbo.Autobus
    SET
        Estado = @Estado,
        FechaModificacion = SYSDATETIME()
    WHERE IdAutobus = @IdAutobus;
END;
GO



/* ============================================================
   4. sp_Autobus_CambiarEstadoActivo

   Maneja el borrado lógico mediante EstaActivo.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_CambiarEstadoActivo', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_CambiarEstadoActivo
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_CambiarEstadoActivo creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_CambiarEstadoActivo ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_CambiarEstadoActivo
    @IdAutobus INT,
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
        FROM dbo.Autobus
        WHERE IdAutobus = @IdAutobus
    )
    BEGIN
        THROW 50229, 'El autobus especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       No permitir desactivar autobús con asignación activa
       -------------------------------------------------------- */

    IF @EstaActivo = 0
       AND EXISTS
       (
           SELECT 1
           FROM dbo.Asignacion
           WHERE IdAutobus = @IdAutobus
             AND Estado = 'Activa'
       )
    BEGIN
        THROW 50230,
              'No se puede desactivar el autobus porque tiene una asignacion activa.',
              1;
    END;


    /* --------------------------------------------------------
       Actualizar estado lógico
       -------------------------------------------------------- */

    UPDATE dbo.Autobus
    SET
        EstaActivo = @EstaActivo,
        FechaModificacion = SYSDATETIME()
    WHERE IdAutobus = @IdAutobus;
END;
GO



/* ============================================================
   5. sp_Autobus_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_ObtenerPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_ObtenerPorId
    @IdAutobus INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdAutobus,
        Marca,
        Modelo,
        Placa,
        Color,
        Anio,
        NumeroChasis,
        CapacidadPasajeros,
        FechaAdquisicion,
        Kilometraje,
        Estado,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Autobus
    WHERE IdAutobus = @IdAutobus;
END;
GO



/* ============================================================
   6. sp_Autobus_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdAutobus,
        Marca,
        Modelo,
        Placa,
        Color,
        Anio,
        NumeroChasis,
        CapacidadPasajeros,
        FechaAdquisicion,
        Kilometraje,
        Estado,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Autobus
    ORDER BY
        Marca ASC,
        Modelo ASC,
        Placa ASC;
END;
GO



/* ============================================================
   7. sp_Autobus_Buscar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_Buscar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_Buscar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_Buscar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_Buscar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_Buscar
    @Busqueda NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Texto NVARCHAR(100);

    SET @Texto = LTRIM(RTRIM(ISNULL(@Busqueda, N'')));


    SELECT
        IdAutobus,
        Marca,
        Modelo,
        Placa,
        Color,
        Anio,
        NumeroChasis,
        CapacidadPasajeros,
        FechaAdquisicion,
        Kilometraje,
        Estado,
        EstaActivo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Autobus
    WHERE
        @Texto = N''
        OR Marca LIKE N'%' + @Texto + N'%'
        OR Modelo LIKE N'%' + @Texto + N'%'
        OR Placa LIKE N'%' + @Texto + N'%'
        OR NumeroChasis LIKE N'%' + @Texto + N'%'
        OR Color LIKE N'%' + @Texto + N'%'
    ORDER BY
        Marca ASC,
        Modelo ASC,
        Placa ASC;
END;
GO



/* ============================================================
   8. sp_Autobus_ListarDisponibles

   Un autobús está disponible cuando:

   - EstaActivo = 1
   - Estado = 'Disponible'
   - No posee asignación activa
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_ListarDisponibles', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_ListarDisponibles
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_ListarDisponibles creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_ListarDisponibles ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_ListarDisponibles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.IdAutobus,
        A.Marca,
        A.Modelo,
        A.Placa,
        A.Color,
        A.Anio,
        A.CapacidadPasajeros,
        A.Kilometraje
    FROM dbo.Autobus AS A
    WHERE
        A.EstaActivo = 1

        AND A.Estado = 'Disponible'

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion AS AG
            WHERE AG.IdAutobus = A.IdAutobus
              AND AG.Estado = 'Activa'
        )

    ORDER BY
        A.Marca ASC,
        A.Modelo ASC,
        A.Placa ASC;
END;
GO



/* ============================================================
   9. sp_Autobus_ExistePlaca

   @IdAutobusExcluir:
   - NULL al crear.
   - Id del autobús actual al editar.

   Retorna:
   Existe = 1  -> placa utilizada.
   Existe = 0  -> placa disponible.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_ExistePlaca', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_ExistePlaca
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_ExistePlaca creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_ExistePlaca ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_ExistePlaca
    @Placa VARCHAR(15),
    @IdAutobusExcluir INT = NULL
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
                    FROM dbo.Autobus
                    WHERE Placa = LTRIM(RTRIM(@Placa))
                      AND
                      (
                          @IdAutobusExcluir IS NULL
                          OR IdAutobus <> @IdAutobusExcluir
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
   10. sp_Autobus_ExisteNumeroChasis

   @IdAutobusExcluir:
   - NULL al crear.
   - Id del autobús actual al editar.

   Retorna:
   Existe = 1  -> chasis utilizado.
   Existe = 0  -> chasis disponible.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Autobus_ExisteNumeroChasis', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Autobus_ExisteNumeroChasis
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Autobus_ExisteNumeroChasis creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Autobus_ExisteNumeroChasis ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Autobus_ExisteNumeroChasis
    @NumeroChasis VARCHAR(50),
    @IdAutobusExcluir INT = NULL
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
                    FROM dbo.Autobus
                    WHERE NumeroChasis = LTRIM(RTRIM(@NumeroChasis))
                      AND
                      (
                          @IdAutobusExcluir IS NULL
                          OR IdAutobus <> @IdAutobusExcluir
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
PRINT 'Procedimientos de Autobus procesados correctamente.';
PRINT '============================================================';
GO