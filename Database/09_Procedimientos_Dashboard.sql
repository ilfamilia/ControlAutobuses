USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - DASHBOARD

   Incluye:
   1. sp_Dashboard_ObtenerContadores
   2. sp_Dashboard_ListarAsignacionesRecientes
   3. sp_Dashboard_ListarAutobusesNoDisponibles
   ============================================================ */


/* ============================================================
   1. sp_Dashboard_ObtenerContadores
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Dashboard_ObtenerContadores', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Dashboard_ObtenerContadores
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Dashboard_ObtenerContadores creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Dashboard_ObtenerContadores ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Dashboard_ObtenerContadores
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Total de choferes activos
       -------------------------------------------------------- */

    DECLARE @TotalChoferes INT;

    SELECT
        @TotalChoferes = COUNT(*)
    FROM dbo.Chofer
    WHERE EstaActivo = 1;


    /* --------------------------------------------------------
       Choferes disponibles

       Disponible:
       - Activo
       - Licencia vigente
       - Sin asignación activa
       -------------------------------------------------------- */

    DECLARE @ChoferesDisponibles INT;

    SELECT
        @ChoferesDisponibles = COUNT(*)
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
        );


    /* --------------------------------------------------------
       Total de autobuses activos
       -------------------------------------------------------- */

    DECLARE @TotalAutobuses INT;

    SELECT
        @TotalAutobuses = COUNT(*)
    FROM dbo.Autobus
    WHERE EstaActivo = 1;


    /* --------------------------------------------------------
       Autobuses disponibles

       Disponible:
       - Activo
       - Estado operativo Disponible
       - Sin asignación activa
       -------------------------------------------------------- */

    DECLARE @AutobusesDisponibles INT;

    SELECT
        @AutobusesDisponibles = COUNT(*)
    FROM dbo.Autobus AS B
    WHERE
        B.EstaActivo = 1

        AND B.Estado = 'Disponible'

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion AS A
            WHERE A.IdAutobus = B.IdAutobus
              AND A.Estado = 'Activa'
        );


    /* --------------------------------------------------------
       Total de rutas activas
       -------------------------------------------------------- */

    DECLARE @TotalRutas INT;

    SELECT
        @TotalRutas = COUNT(*)
    FROM dbo.Ruta
    WHERE EstaActiva = 1;


    /* --------------------------------------------------------
       Rutas disponibles

       Disponible:
       - Activa
       - Sin asignación activa
       -------------------------------------------------------- */

    DECLARE @RutasDisponibles INT;

    SELECT
        @RutasDisponibles = COUNT(*)
    FROM dbo.Ruta AS R
    WHERE
        R.EstaActiva = 1

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Asignacion AS A
            WHERE A.IdRuta = R.IdRuta
              AND A.Estado = 'Activa'
        );


    /* --------------------------------------------------------
       Asignaciones activas
       -------------------------------------------------------- */

    DECLARE @AsignacionesActivas INT;

    SELECT
        @AsignacionesActivas = COUNT(*)
    FROM dbo.Asignacion
    WHERE Estado = 'Activa';


    /* --------------------------------------------------------
       Resultado
       -------------------------------------------------------- */

    SELECT
        @TotalChoferes AS TotalChoferes,
        @ChoferesDisponibles AS ChoferesDisponibles,

        @TotalAutobuses AS TotalAutobuses,
        @AutobusesDisponibles AS AutobusesDisponibles,

        @TotalRutas AS TotalRutas,
        @RutasDisponibles AS RutasDisponibles,

        @AsignacionesActivas AS AsignacionesActivas;
END;
GO



/* ============================================================
   2. sp_Dashboard_ListarAsignacionesRecientes

   @Cantidad:
   - Valor predeterminado: 5
   - Mínimo permitido: 1
   - Máximo permitido: 20
   ============================================================ */

IF OBJECT_ID(
    N'dbo.sp_Dashboard_ListarAsignacionesRecientes',
    N'P'
) IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Dashboard_ListarAsignacionesRecientes
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Dashboard_ListarAsignacionesRecientes creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Dashboard_ListarAsignacionesRecientes ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Dashboard_ListarAsignacionesRecientes
    @Cantidad INT = 5
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar cantidad
       -------------------------------------------------------- */

    IF @Cantidad IS NULL
       OR @Cantidad < 1
       OR @Cantidad > 20
    BEGIN
        THROW 50601,
              'La cantidad de asignaciones debe estar entre 1 y 20.',
              1;
    END;


    /* --------------------------------------------------------
       Obtener asignaciones recientes
       -------------------------------------------------------- */

    SELECT TOP (@Cantidad)

        A.IdAsignacion,

        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        B.Placa AS PlacaAutobus,

        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta,

        A.Estado,
        A.FechaHoraInicio,
        A.FechaHoraFin

    FROM dbo.Asignacion AS A

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    ORDER BY
        A.FechaCreacion DESC,
        A.IdAsignacion DESC;
END;
GO



/* ============================================================
   3. sp_Dashboard_ListarAutobusesNoDisponibles

   Incluye solamente autobuses administrativamente activos.

   Un autobús se considera no disponible cuando:
   - Estado <> 'Disponible'
   - O posee una asignación activa
   ============================================================ */

IF OBJECT_ID(
    N'dbo.sp_Dashboard_ListarAutobusesNoDisponibles',
    N'P'
) IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Dashboard_ListarAutobusesNoDisponibles
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Dashboard_ListarAutobusesNoDisponibles creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Dashboard_ListarAutobusesNoDisponibles ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Dashboard_ListarAutobusesNoDisponibles
AS
BEGIN
    SET NOCOUNT ON;


    SELECT
        B.IdAutobus,
        B.Marca,
        B.Modelo,
        B.Placa,
        B.Estado,

        CASE

            WHEN B.Estado = 'Mantenimiento'
                 AND EXISTS
                 (
                     SELECT 1
                     FROM dbo.Asignacion AS A
                     WHERE A.IdAutobus = B.IdAutobus
                       AND A.Estado = 'Activa'
                 )
            THEN N'Mantenimiento / Asignacion activa'


            WHEN B.Estado = 'FueraDeServicio'
                 AND EXISTS
                 (
                     SELECT 1
                     FROM dbo.Asignacion AS A
                     WHERE A.IdAutobus = B.IdAutobus
                       AND A.Estado = 'Activa'
                 )
            THEN N'Fuera de servicio / Asignacion activa'


            WHEN B.Estado = 'Mantenimiento'
            THEN N'Mantenimiento'


            WHEN B.Estado = 'FueraDeServicio'
            THEN N'Fuera de servicio'


            WHEN EXISTS
                 (
                     SELECT 1
                     FROM dbo.Asignacion AS A
                     WHERE A.IdAutobus = B.IdAutobus
                       AND A.Estado = 'Activa'
                 )
            THEN N'Asignacion activa'


            ELSE N'No disponible'

        END AS MotivoNoDisponibilidad

    FROM dbo.Autobus AS B

    WHERE
        B.EstaActivo = 1

        AND
        (
            B.Estado <> 'Disponible'

            OR EXISTS
            (
                SELECT 1
                FROM dbo.Asignacion AS A
                WHERE A.IdAutobus = B.IdAutobus
                  AND A.Estado = 'Activa'
            )
        )

    ORDER BY
        B.Placa ASC;
END;
GO



/* ============================================================
   VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de Dashboard procesados correctamente.';
PRINT '============================================================';
GO