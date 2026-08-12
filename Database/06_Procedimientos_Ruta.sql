USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - RUTA

   Incluye:
   1. sp_Ruta_Insertar
   2. sp_Ruta_Actualizar
   3. sp_Ruta_CambiarEstado
   4. sp_Ruta_ObtenerPorId
   5. sp_Ruta_Listar
   6. sp_Ruta_Buscar
   7. sp_Ruta_ListarDisponibles
   8. sp_Ruta_ExisteCodigo
   ============================================================ */


/* ============================================================
   1. sp_Ruta_Insertar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_Insertar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_Insertar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_Insertar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_Insertar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_Insertar
    @Codigo VARCHAR(20),
    @Nombre NVARCHAR(100),
    @Origen NVARCHAR(100),
    @Destino NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @DistanciaKm DECIMAL(8,2) = NULL,
    @DuracionEstimadaMinutos SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Codigo)), '') IS NULL
    BEGIN
        THROW 50301, 'El codigo de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
    BEGIN
        THROW 50302, 'El nombre de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Origen)), N'') IS NULL
    BEGIN
        THROW 50303, 'El origen de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Destino)), N'') IS NULL
    BEGIN
        THROW 50304, 'El destino de la ruta es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar distancia
       -------------------------------------------------------- */

    IF @DistanciaKm IS NOT NULL
       AND @DistanciaKm <= 0
    BEGIN
        THROW 50305, 'La distancia de la ruta debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar duración estimada
       -------------------------------------------------------- */

    IF @DuracionEstimadaMinutos IS NOT NULL
       AND @DuracionEstimadaMinutos <= 0
    BEGIN
        THROW 50306, 'La duracion estimada debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar código duplicado
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Ruta
        WHERE Codigo = LTRIM(RTRIM(@Codigo))
    )
    BEGIN
        THROW 50307, 'El codigo de la ruta ya se encuentra registrado.', 1;
    END;


    /* --------------------------------------------------------
       Insertar
       -------------------------------------------------------- */

    INSERT INTO dbo.Ruta
    (
        Codigo,
        Nombre,
        Origen,
        Destino,
        Descripcion,
        DistanciaKm,
        DuracionEstimadaMinutos
    )
    VALUES
    (
        LTRIM(RTRIM(@Codigo)),
        LTRIM(RTRIM(@Nombre)),
        LTRIM(RTRIM(@Origen)),
        LTRIM(RTRIM(@Destino)),
        NULLIF(LTRIM(RTRIM(@Descripcion)), N''),
        @DistanciaKm,
        @DuracionEstimadaMinutos
    );


    /* --------------------------------------------------------
       Retornar Id generado
       -------------------------------------------------------- */

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdRuta;
END;
GO



/* ============================================================
   2. sp_Ruta_Actualizar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_Actualizar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_Actualizar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_Actualizar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_Actualizar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_Actualizar
    @IdRuta INT,
    @Codigo VARCHAR(20),
    @Nombre NVARCHAR(100),
    @Origen NVARCHAR(100),
    @Destino NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @DistanciaKm DECIMAL(8,2) = NULL,
    @DuracionEstimadaMinutos SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Ruta
        WHERE IdRuta = @IdRuta
    )
    BEGIN
        THROW 50308, 'La ruta especificada no existe.', 1;
    END;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@Codigo)), '') IS NULL
    BEGIN
        THROW 50309, 'El codigo de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
    BEGIN
        THROW 50310, 'El nombre de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Origen)), N'') IS NULL
    BEGIN
        THROW 50311, 'El origen de la ruta es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@Destino)), N'') IS NULL
    BEGIN
        THROW 50312, 'El destino de la ruta es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar distancia
       -------------------------------------------------------- */

    IF @DistanciaKm IS NOT NULL
       AND @DistanciaKm <= 0
    BEGIN
        THROW 50313, 'La distancia de la ruta debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar duración estimada
       -------------------------------------------------------- */

    IF @DuracionEstimadaMinutos IS NOT NULL
       AND @DuracionEstimadaMinutos <= 0
    BEGIN
        THROW 50314, 'La duracion estimada debe ser mayor que cero.', 1;
    END;


    /* --------------------------------------------------------
       Validar código duplicado en otra ruta
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Ruta
        WHERE Codigo = LTRIM(RTRIM(@Codigo))
          AND IdRuta <> @IdRuta
    )
    BEGIN
        THROW 50315, 'El codigo ya pertenece a otra ruta.', 1;
    END;


    /* --------------------------------------------------------
       Actualizar
       -------------------------------------------------------- */

    UPDATE dbo.Ruta
    SET
        Codigo = LTRIM(RTRIM(@Codigo)),
        Nombre = LTRIM(RTRIM(@Nombre)),
        Origen = LTRIM(RTRIM(@Origen)),
        Destino = LTRIM(RTRIM(@Destino)),
        Descripcion = NULLIF(LTRIM(RTRIM(@Descripcion)), N''),
        DistanciaKm = @DistanciaKm,
        DuracionEstimadaMinutos = @DuracionEstimadaMinutos,
        FechaModificacion = SYSDATETIME()
    WHERE IdRuta = @IdRuta;
END;
GO



/* ============================================================
   3. sp_Ruta_CambiarEstado

   Maneja el borrado lógico mediante EstaActiva.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_CambiarEstado', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_CambiarEstado
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_CambiarEstado creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_CambiarEstado ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_CambiarEstado
    @IdRuta INT,
    @EstaActiva BIT
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Ruta
        WHERE IdRuta = @IdRuta
    )
    BEGIN
        THROW 50316, 'La ruta especificada no existe.', 1;
    END;


    /* --------------------------------------------------------
       No permitir desactivar una ruta con asignación activa
       -------------------------------------------------------- */

    IF @EstaActiva = 0
       AND EXISTS
       (
           SELECT 1
           FROM dbo.Asignacion
           WHERE IdRuta = @IdRuta
             AND Estado = 'Activa'
       )
    BEGIN
        THROW 50317,
              'No se puede desactivar la ruta porque tiene una asignacion activa.',
              1;
    END;


    /* --------------------------------------------------------
       Actualizar estado lógico
       -------------------------------------------------------- */

    UPDATE dbo.Ruta
    SET
        EstaActiva = @EstaActiva,
        FechaModificacion = SYSDATETIME()
    WHERE IdRuta = @IdRuta;
END;
GO



/* ============================================================
   4. sp_Ruta_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_ObtenerPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_ObtenerPorId
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRuta,
        Codigo,
        Nombre,
        Origen,
        Destino,
        Descripcion,
        DistanciaKm,
        DuracionEstimadaMinutos,
        EstaActiva,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Ruta
    WHERE IdRuta = @IdRuta;
END;
GO



/* ============================================================
   5. sp_Ruta_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRuta,
        Codigo,
        Nombre,
        Origen,
        Destino,
        Descripcion,
        DistanciaKm,
        DuracionEstimadaMinutos,
        EstaActiva,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Ruta
    ORDER BY
        Codigo ASC,
        Nombre ASC;
END;
GO



/* ============================================================
   6. sp_Ruta_Buscar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_Buscar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_Buscar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_Buscar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_Buscar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_Buscar
    @Busqueda NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Texto NVARCHAR(100);

    SET @Texto = LTRIM(RTRIM(ISNULL(@Busqueda, N'')));


    SELECT
        IdRuta,
        Codigo,
        Nombre,
        Origen,
        Destino,
        Descripcion,
        DistanciaKm,
        DuracionEstimadaMinutos,
        EstaActiva,
        FechaCreacion,
        FechaModificacion
    FROM dbo.Ruta
    WHERE
        @Texto = N''
        OR Codigo LIKE N'%' + @Texto + N'%'
        OR Nombre LIKE N'%' + @Texto + N'%'
        OR Origen LIKE N'%' + @Texto + N'%'
        OR Destino LIKE N'%' + @Texto + N'%'
        OR Descripcion LIKE N'%' + @Texto + N'%'
    ORDER BY
        Codigo ASC,
        Nombre ASC;
END;
GO



/* ============================================================
   7. sp_Ruta_ListarDisponibles

   Una ruta está disponible cuando:

   - EstaActiva = 1
   - No posee asignación activa
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_ListarDisponibles', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_ListarDisponibles
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_ListarDisponibles creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_ListarDisponibles ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_ListarDisponibles
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        R.IdRuta,
        R.Codigo,
        R.Nombre,
        R.Origen,
        R.Destino,
        R.DistanciaKm,
        R.DuracionEstimadaMinutos
    FROM dbo.Ruta AS R
    WHERE
        R.EstaActiva = 1

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion AS A
            WHERE A.IdRuta = R.IdRuta
              AND A.Estado = 'Activa'
        )

    ORDER BY
        R.Codigo ASC,
        R.Nombre ASC;
END;
GO



/* ============================================================
   8. sp_Ruta_ExisteCodigo

   @IdRutaExcluir:
   - NULL al crear.
   - Id de la ruta actual al editar.

   Retorna:
   Existe = 1  -> código utilizado.
   Existe = 0  -> código disponible.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Ruta_ExisteCodigo', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Ruta_ExisteCodigo
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Ruta_ExisteCodigo creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Ruta_ExisteCodigo ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Ruta_ExisteCodigo
    @Codigo VARCHAR(20),
    @IdRutaExcluir INT = NULL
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
                    FROM dbo.Ruta
                    WHERE Codigo = LTRIM(RTRIM(@Codigo))
                      AND
                      (
                          @IdRutaExcluir IS NULL
                          OR IdRuta <> @IdRutaExcluir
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
PRINT 'Procedimientos de Ruta procesados correctamente.';
PRINT '============================================================';
GO