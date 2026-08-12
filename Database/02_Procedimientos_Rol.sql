USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - ROL

   Incluye:
   - sp_Rol_Listar
   - sp_Rol_ObtenerPorId
   ============================================================ */


/* ============================================================
   1. sp_Rol_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Rol_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Rol_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Rol_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Rol_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Rol_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRol,
        Nombre,
        Descripcion
    FROM dbo.Rol
    ORDER BY Nombre ASC;
END;
GO


/* ============================================================
   2. sp_Rol_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Rol_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Rol_ObtenerPorId
            @IdRol INT
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Rol_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Rol_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Rol_ObtenerPorId
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdRol,
        Nombre,
        Descripcion
    FROM dbo.Rol
    WHERE IdRol = @IdRol;
END;
GO


/* ============================================================
   VERIFICACIÓN
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de Rol procesados correctamente.';
PRINT '============================================================';
GO