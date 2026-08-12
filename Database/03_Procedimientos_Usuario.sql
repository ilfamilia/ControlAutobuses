USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - USUARIO

   Incluye:
   1. sp_Usuario_Insertar
   2. sp_Usuario_Actualizar
   3. sp_Usuario_CambiarEstado
   4. sp_Usuario_CambiarContrasena
   5. sp_Usuario_ObtenerPorId
   6. sp_Usuario_Listar
   7. sp_Usuario_ObtenerPorNombreUsuario
   8. sp_Usuario_ActualizarUltimoAcceso
   ============================================================ */


/* ============================================================
   1. sp_Usuario_Insertar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_Insertar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_Insertar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_Insertar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_Insertar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_Insertar
    @NombreUsuario NVARCHAR(50),
    @ContrasenaHash VARCHAR(255),
    @NombreCompleto NVARCHAR(120),
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;

    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@NombreUsuario)), N'') IS NULL
    BEGIN
        THROW 50001, 'El nombre de usuario es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@ContrasenaHash)), '') IS NULL
    BEGIN
        THROW 50002, 'El hash de la contrasena es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NombreCompleto)), N'') IS NULL
    BEGIN
        THROW 50003, 'El nombre completo es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar nombre de usuario único
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE NombreUsuario = LTRIM(RTRIM(@NombreUsuario))
    )
    BEGIN
        THROW 50004, 'El nombre de usuario ya se encuentra registrado.', 1;
    END;


    /* --------------------------------------------------------
       Validar rol
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Rol
        WHERE IdRol = @IdRol
    )
    BEGIN
        THROW 50005, 'El rol especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Insertar usuario
       -------------------------------------------------------- */

    INSERT INTO dbo.Usuario
    (
        NombreUsuario,
        ContrasenaHash,
        NombreCompleto,
        IdRol
    )
    VALUES
    (
        LTRIM(RTRIM(@NombreUsuario)),
        @ContrasenaHash,
        LTRIM(RTRIM(@NombreCompleto)),
        @IdRol
    );


    /* --------------------------------------------------------
       Retornar Id generado
       -------------------------------------------------------- */

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdUsuario;
END;
GO



/* ============================================================
   2. sp_Usuario_Actualizar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_Actualizar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_Actualizar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_Actualizar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_Actualizar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_Actualizar
    @IdUsuario INT,
    @NombreUsuario NVARCHAR(50),
    @NombreCompleto NVARCHAR(120),
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;


    /* --------------------------------------------------------
       Validar existencia del usuario
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE IdUsuario = @IdUsuario
    )
    BEGIN
        THROW 50006, 'El usuario especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Validar campos obligatorios
       -------------------------------------------------------- */

    IF NULLIF(LTRIM(RTRIM(@NombreUsuario)), N'') IS NULL
    BEGIN
        THROW 50007, 'El nombre de usuario es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NombreCompleto)), N'') IS NULL
    BEGIN
        THROW 50008, 'El nombre completo es obligatorio.', 1;
    END;


    /* --------------------------------------------------------
       Validar nombre de usuario duplicado

       Se permite conservar el NombreUsuario del mismo usuario.
       -------------------------------------------------------- */

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE NombreUsuario = LTRIM(RTRIM(@NombreUsuario))
          AND IdUsuario <> @IdUsuario
    )
    BEGIN
        THROW 50009, 'El nombre de usuario ya pertenece a otro usuario.', 1;
    END;


    /* --------------------------------------------------------
       Validar rol
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Rol
        WHERE IdRol = @IdRol
    )
    BEGIN
        THROW 50010, 'El rol especificado no existe.', 1;
    END;


    /* --------------------------------------------------------
       Actualizar
       -------------------------------------------------------- */

    UPDATE dbo.Usuario
    SET
        NombreUsuario = LTRIM(RTRIM(@NombreUsuario)),
        NombreCompleto = LTRIM(RTRIM(@NombreCompleto)),
        IdRol = @IdRol
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   3. sp_Usuario_CambiarEstado
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_CambiarEstado', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_CambiarEstado
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_CambiarEstado creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_CambiarEstado ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_CambiarEstado
    @IdUsuario INT,
    @EstaActivo BIT
AS
BEGIN
    SET NOCOUNT ON;


    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE IdUsuario = @IdUsuario
    )
    BEGIN
        THROW 50011, 'El usuario especificado no existe.', 1;
    END;


    UPDATE dbo.Usuario
    SET EstaActivo = @EstaActivo
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   4. sp_Usuario_CambiarContrasena
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_CambiarContrasena', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_CambiarContrasena
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_CambiarContrasena creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_CambiarContrasena ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_CambiarContrasena
    @IdUsuario INT,
    @ContrasenaHash VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;


    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE IdUsuario = @IdUsuario
    )
    BEGIN
        THROW 50012, 'El usuario especificado no existe.', 1;
    END;


    IF NULLIF(LTRIM(RTRIM(@ContrasenaHash)), '') IS NULL
    BEGIN
        THROW 50013, 'El hash de la nueva contrasena es obligatorio.', 1;
    END;


    UPDATE dbo.Usuario
    SET ContrasenaHash = @ContrasenaHash
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   5. sp_Usuario_ObtenerPorId
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_ObtenerPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_ObtenerPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_ObtenerPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_ObtenerPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_ObtenerPorId
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.IdUsuario,
        U.NombreUsuario,
        U.NombreCompleto,
        U.IdRol,
        R.Nombre AS NombreRol,
        U.EstaActivo,
        U.FechaCreacion,
        U.FechaUltimoAcceso
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    WHERE U.IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   6. sp_Usuario_Listar
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_Listar', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_Listar
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_Listar creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_Listar ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.IdUsuario,
        U.NombreUsuario,
        U.NombreCompleto,
        U.IdRol,
        R.Nombre AS NombreRol,
        U.EstaActivo,
        U.FechaCreacion,
        U.FechaUltimoAcceso
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    ORDER BY
        U.NombreCompleto ASC,
        U.NombreUsuario ASC;
END;
GO



/* ============================================================
   7. sp_Usuario_ObtenerPorNombreUsuario

   IMPORTANTE:
   Este procedimiento es específicamente para autenticación.
   Por eso sí retorna ContrasenaHash.

   Las consultas administrativas NO exponen este campo.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_ObtenerPorNombreUsuario', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_ObtenerPorNombreUsuario
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_ObtenerPorNombreUsuario creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_ObtenerPorNombreUsuario ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_ObtenerPorNombreUsuario
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.IdUsuario,
        U.NombreUsuario,
        U.ContrasenaHash,
        U.NombreCompleto,
        U.IdRol,
        R.Nombre AS NombreRol,
        U.EstaActivo
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    WHERE U.NombreUsuario = LTRIM(RTRIM(@NombreUsuario));
END;
GO



/* ============================================================
   8. sp_Usuario_ActualizarUltimoAcceso
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_ActualizarUltimoAcceso', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_ActualizarUltimoAcceso
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_ActualizarUltimoAcceso creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_ActualizarUltimoAcceso ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_ActualizarUltimoAcceso
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;


    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Usuario
        WHERE IdUsuario = @IdUsuario
    )
    BEGIN
        THROW 50014, 'El usuario especificado no existe.', 1;
    END;


    UPDATE dbo.Usuario
    SET FechaUltimoAcceso = SYSDATETIME()
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'Procedimientos de Usuario procesados correctamente.';
PRINT '============================================================';
GO