USE ControlAutobusesDB;
GO


/* ============================================================
   PROCEDIMIENTOS ALMACENADOS - USUARIO

   Incluye:
   1. sp_Usuario_Insertar
   2. sp_Usuario_Actualizar
   3. sp_Usuario_CambiarEstado
   4. sp_Usuario_CambiarContrasena
   5. sp_Usuario_RestablecerContrasena
   6. sp_Usuario_ObtenerPorId
   7. sp_Usuario_Listar
   8. sp_Usuario_ObtenerPorNombreUsuario
   9. sp_Usuario_ObtenerCredencialesPorId
   10. sp_Usuario_ActualizarUltimoAcceso
   11. sp_Usuario_ExisteAlguno
   12. sp_Usuario_CrearAdministradorInicial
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
        IdRol,
        DebeCambiarContrasena
    )
    VALUES
    (
        LTRIM(RTRIM(@NombreUsuario)),
        @ContrasenaHash,
        LTRIM(RTRIM(@NombreCompleto)),
        @IdRol,
        1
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
    SET
        ContrasenaHash = @ContrasenaHash,
        DebeCambiarContrasena = 0
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   5. sp_Usuario_RestablecerContrasena
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_RestablecerContrasena', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_RestablecerContrasena
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_RestablecerContrasena creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_RestablecerContrasena ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_RestablecerContrasena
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
        THROW 50015, 'El usuario especificado no existe.', 1;
    END;


    IF NULLIF(LTRIM(RTRIM(@ContrasenaHash)), '') IS NULL
    BEGIN
        THROW 50016, 'El hash de la contrasena temporal es obligatorio.', 1;
    END;


    UPDATE dbo.Usuario
    SET
        ContrasenaHash = @ContrasenaHash,
        DebeCambiarContrasena = 1
    WHERE IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   6. sp_Usuario_ObtenerPorId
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
        U.DebeCambiarContrasena,
        U.FechaCreacion,
        U.FechaUltimoAcceso
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    WHERE U.IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   7. sp_Usuario_Listar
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
        U.DebeCambiarContrasena,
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
   8. sp_Usuario_ObtenerPorNombreUsuario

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
        U.EstaActivo,
        U.DebeCambiarContrasena
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    WHERE U.NombreUsuario = LTRIM(RTRIM(@NombreUsuario));
END;
GO



/* ============================================================
   9. sp_Usuario_ObtenerCredencialesPorId

   IMPORTANTE:
   Este procedimiento es exclusivamente para operaciones internas
   de seguridad que necesitan verificar las credenciales del usuario.
   Por eso sí retorna ContrasenaHash.

   Presentacion y Controladores NO deben recibir este campo.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_ObtenerCredencialesPorId', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_ObtenerCredencialesPorId
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_ObtenerCredencialesPorId creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_ObtenerCredencialesPorId ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_ObtenerCredencialesPorId
    @IdUsuario INT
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
        U.EstaActivo,
        U.DebeCambiarContrasena
    FROM dbo.Usuario AS U
    INNER JOIN dbo.Rol AS R
        ON R.IdRol = U.IdRol
    WHERE U.IdUsuario = @IdUsuario;
END;
GO



/* ============================================================
   10. sp_Usuario_ActualizarUltimoAcceso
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
   11. sp_Usuario_ExisteAlguno
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_ExisteAlguno', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_ExisteAlguno
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_ExisteAlguno creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_ExisteAlguno ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_ExisteAlguno
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST
    (
        CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM dbo.Usuario
            )
            THEN 1
            ELSE 0
        END
        AS BIT
    ) AS Existe;
END;
GO



/* ============================================================
   12. sp_Usuario_CrearAdministradorInicial

   IMPORTANTE:
   Este procedimiento solo permite crear el primer usuario del
   sistema y asigna el rol Administrador por nombre.
   ============================================================ */

IF OBJECT_ID(N'dbo.sp_Usuario_CrearAdministradorInicial', N'P') IS NULL
BEGIN
    EXEC
    (
        'CREATE PROCEDURE dbo.sp_Usuario_CrearAdministradorInicial
         AS
         BEGIN
             SET NOCOUNT ON;
         END'
    );

    PRINT 'Procedimiento sp_Usuario_CrearAdministradorInicial creado.';
END
ELSE
BEGIN
    PRINT 'El procedimiento sp_Usuario_CrearAdministradorInicial ya existe. Sera actualizado.';
END;
GO


ALTER PROCEDURE dbo.sp_Usuario_CrearAdministradorInicial
    @NombreUsuario NVARCHAR(50),
    @ContrasenaHash VARCHAR(255),
    @NombreCompleto NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@NombreUsuario)), N'') IS NULL
    BEGIN
        THROW 50017, 'El nombre de usuario es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@ContrasenaHash)), '') IS NULL
    BEGIN
        THROW 50018, 'El hash de la contrasena es obligatorio.', 1;
    END;

    IF NULLIF(LTRIM(RTRIM(@NombreCompleto)), N'') IS NULL
    BEGIN
        THROW 50019, 'El nombre completo es obligatorio.', 1;
    END;

    DECLARE @IdRolAdministrador INT;

    SELECT @IdRolAdministrador = IdRol
    FROM dbo.Rol
    WHERE Nombre = N'Administrador';

    IF @IdRolAdministrador IS NULL
    BEGIN
        THROW 50020, 'El rol Administrador no existe.', 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS
        (
            SELECT 1
            FROM dbo.Usuario WITH (TABLOCKX, HOLDLOCK)
        )
        BEGIN
            THROW 50021, 'La configuracion inicial ya fue completada.', 1;
        END;

        INSERT INTO dbo.Usuario
        (
            NombreUsuario,
            ContrasenaHash,
            NombreCompleto,
            IdRol,
            DebeCambiarContrasena
        )
        VALUES
        (
            LTRIM(RTRIM(@NombreUsuario)),
            @ContrasenaHash,
            LTRIM(RTRIM(@NombreCompleto)),
            @IdRolAdministrador,
            1
        );

        DECLARE @IdUsuario INT = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;

        SELECT @IdUsuario AS IdUsuario;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;
    END CATCH;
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