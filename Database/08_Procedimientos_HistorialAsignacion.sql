USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - HISTORIAL ASIGNACION

   Incluye:
   1. sp_HistorialAsignacion_ListarPorAsignacion
   2. sp_HistorialAsignacion_ListarRecientes

   IMPORTANTE:
   HistorialAsignacion se considera información de auditoría.

   No se exponen procedimientos públicos para:
   - Insertar
   - Actualizar
   - Eliminar

   Los registros son creados automáticamente por los
   procedimientos transaccionales de Asignacion.
   ============================================================ */


/* ============================================================
   1. sp_HistorialAsignacion_ListarPorAsignacion

   Devuelve cronológicamente todos los cambios registrados
   para una asignación determinada.
   ============================================================ */

IF OBJECT_ID(
    N'dbo.sp_HistorialAsignacion_ListarPorAsignacion',
    N'P'
) IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_HistorialAsignacion_ListarPorAsignacion
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_HistorialAsignacion_ListarPorAsignacion creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_HistorialAsignacion_ListarPorAsignacion ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_HistorialAsignacion_ListarPorAsignacion
    @IdAsignacion INT
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia de la asignación

       Aunque una asignación normalmente tendrá historial,
       validamos primero su existencia para diferenciar:

       - Asignación inexistente
       - Asignación existente sin registros de historial
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Asignacion
        WHERE IdAsignacion = @IdAsignacion
    )
    BEGIN
        THROW 50501,
              'La asignacion especificada no existe.',
              1;
    END;


    /* --------------------------------------------------------
       Obtener historial completo

       Se ordena cronológicamente para mostrar la evolución
       natural de la asignación.
       -------------------------------------------------------- */

    SELECT
        H.IdHistorialAsignacion,
        H.IdAsignacion,

        H.IdUsuario,
        U.NombreUsuario,
        U.NombreCompleto,

        H.EstadoAnterior,
        H.EstadoNuevo,
        H.Observacion,
        H.FechaCambio

    FROM dbo.HistorialAsignacion AS H

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = H.IdUsuario

    WHERE H.IdAsignacion = @IdAsignacion

    ORDER BY
        H.FechaCambio ASC,
        H.IdHistorialAsignacion ASC;
END;
GO



/* ============================================================
   2. sp_HistorialAsignacion_ListarRecientes

   Devuelve los cambios más recientes del sistema.

   @Cantidad:
   - Valor predeterminado: 20
   - Mínimo permitido: 1
   - Máximo permitido: 100

   Incluye información contextual sobre:
   - Usuario
   - Chofer
   - Autobús
   - Ruta
   - Cambio realizado
   ============================================================ */

IF OBJECT_ID(
    N'dbo.sp_HistorialAsignacion_ListarRecientes',
    N'P'
) IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_HistorialAsignacion_ListarRecientes
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_HistorialAsignacion_ListarRecientes creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_HistorialAsignacion_ListarRecientes ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_HistorialAsignacion_ListarRecientes
    @Cantidad INT = 20
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar cantidad solicitada
       -------------------------------------------------------- */

    IF @Cantidad IS NULL
       OR @Cantidad < 1
       OR @Cantidad > 100
    BEGIN
        THROW 50502,
              'La cantidad de registros debe estar entre 1 y 100.',
              1;
    END;


    /* --------------------------------------------------------
       Obtener actividad reciente

       El JOIN con Asignacion permite proporcionar contexto
       operativo del cambio registrado.
       -------------------------------------------------------- */

    SELECT TOP (@Cantidad)

        H.IdHistorialAsignacion,
        H.IdAsignacion,

        H.EstadoAnterior,
        H.EstadoNuevo,
        H.Observacion,
        H.FechaCambio,

        H.IdUsuario,
        U.NombreUsuario,
        U.NombreCompleto AS NombreUsuarioCompleto,

        A.IdChofer,
        CONCAT(C.Nombres, N' ', C.Apellidos) AS NombreChofer,

        A.IdAutobus,
        B.Placa AS PlacaAutobus,
        CONCAT(B.Marca, N' ', B.Modelo) AS Autobus,

        A.IdRuta,
        R.Codigo AS CodigoRuta,
        R.Nombre AS NombreRuta

    FROM dbo.HistorialAsignacion AS H

    INNER JOIN dbo.Asignacion AS A
        ON A.IdAsignacion = H.IdAsignacion

    INNER JOIN dbo.Usuario AS U
        ON U.IdUsuario = H.IdUsuario

    INNER JOIN dbo.Chofer AS C
        ON C.IdChofer = A.IdChofer

    INNER JOIN dbo.Autobus AS B
        ON B.IdAutobus = A.IdAutobus

    INNER JOIN dbo.Ruta AS R
        ON R.IdRuta = A.IdRuta

    ORDER BY
        H.FechaCambio DESC,
        H.IdHistorialAsignacion DESC;
END;
GO



/* ============================================================
   VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de HistorialAsignacion procesados correctamente.';
PRINT '============================================================';
GO