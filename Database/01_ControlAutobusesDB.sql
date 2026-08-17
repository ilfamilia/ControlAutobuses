/* ============================================================
   PROYECTO: Sistema de Control de Autobuses
   BASE DE DATOS: ControlAutobusesDB

   Incluye:
   - Creación condicional de la base de datos.
   - Creación condicional de tablas.
   - Primary Keys.
   - Foreign Keys.
   - UNIQUE.
   - CHECK.
   - DEFAULT.
   - Índices.
   - Índices únicos filtrados para asignaciones activas.
   - Roles iniciales.

   NO incluye:
   - Procedimientos almacenados.
   ============================================================ */

USE master;
GO


/* ============================================================
   1. CREAR BASE DE DATOS
   ============================================================ */

IF DB_ID(N'ControlAutobusesDB') IS NULL
BEGIN
    CREATE DATABASE ControlAutobusesDB;

    PRINT 'Base de datos ControlAutobusesDB creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos ControlAutobusesDB ya existe.';
END;
GO


USE ControlAutobusesDB;
GO


/* ============================================================
   2. TABLA ROL
   ============================================================ */

IF OBJECT_ID(N'dbo.Rol', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rol
    (
        IdRol INT IDENTITY(1,1) NOT NULL,

        Nombre NVARCHAR(50) NOT NULL,

        Descripcion NVARCHAR(150) NULL,

        CONSTRAINT PK_Rol
            PRIMARY KEY (IdRol),

        CONSTRAINT UQ_Rol_Nombre
            UNIQUE (Nombre)
    );

    PRINT 'Tabla Rol creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Rol ya existe.';
END;
GO


/* ============================================================
   3. TABLA CHOFER
   ============================================================ */

IF OBJECT_ID(N'dbo.Chofer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Chofer
    (
        IdChofer INT IDENTITY(1,1) NOT NULL,

        Nombres NVARCHAR(80) NOT NULL,

        Apellidos NVARCHAR(80) NOT NULL,

        Cedula VARCHAR(11) NOT NULL,

        FechaNacimiento DATE NOT NULL,

        NumeroLicencia VARCHAR(30) NOT NULL,

        FechaVencimientoLicencia DATE NOT NULL,

        Telefono VARCHAR(20) NULL,

        Direccion NVARCHAR(200) NULL,

        EstaActivo BIT NOT NULL
            CONSTRAINT DF_Chofer_EstaActivo
            DEFAULT (1),

        FechaCreacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_Chofer_FechaCreacion
            DEFAULT (SYSDATETIME()),

        FechaModificacion DATETIME2(0) NULL,

        CONSTRAINT PK_Chofer
            PRIMARY KEY (IdChofer),

        CONSTRAINT UQ_Chofer_Cedula
            UNIQUE (Cedula),

        CONSTRAINT UQ_Chofer_NumeroLicencia
            UNIQUE (NumeroLicencia),

        CONSTRAINT CK_Chofer_FechaNacimiento
            CHECK
            (
                FechaNacimiento <= CAST(GETDATE() AS DATE)
            )
    );

    PRINT 'Tabla Chofer creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Chofer ya existe.';
END;
GO


/* ============================================================
   4. TABLA AUTOBUS
   ============================================================ */

IF OBJECT_ID(N'dbo.Autobus', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Autobus
    (
        IdAutobus INT IDENTITY(1,1) NOT NULL,

        Marca NVARCHAR(50) NOT NULL,

        Modelo NVARCHAR(50) NOT NULL,

        Placa VARCHAR(15) NOT NULL,

        Color NVARCHAR(30) NOT NULL,

        Anio SMALLINT NOT NULL,

        NumeroChasis VARCHAR(50) NOT NULL,

        CapacidadPasajeros SMALLINT NOT NULL,

        FechaAdquisicion DATE NULL,

        Kilometraje DECIMAL(10,1) NOT NULL
            CONSTRAINT DF_Autobus_Kilometraje
            DEFAULT (0),

        Estado VARCHAR(20) NOT NULL
            CONSTRAINT DF_Autobus_Estado
            DEFAULT ('Disponible'),

        EstaActivo BIT NOT NULL
            CONSTRAINT DF_Autobus_EstaActivo
            DEFAULT (1),

        FechaCreacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_Autobus_FechaCreacion
            DEFAULT (SYSDATETIME()),

        FechaModificacion DATETIME2(0) NULL,

        CONSTRAINT PK_Autobus
            PRIMARY KEY (IdAutobus),

        CONSTRAINT UQ_Autobus_Placa
            UNIQUE (Placa),

        CONSTRAINT UQ_Autobus_NumeroChasis
            UNIQUE (NumeroChasis),

        CONSTRAINT CK_Autobus_Anio
            CHECK
            (
                Anio >= 1900
                AND Anio <= YEAR(GETDATE()) + 1
            ),

        CONSTRAINT CK_Autobus_CapacidadPasajeros
            CHECK
            (
                CapacidadPasajeros > 0
            ),

        CONSTRAINT CK_Autobus_Kilometraje
            CHECK
            (
                Kilometraje >= 0
            ),

        CONSTRAINT CK_Autobus_Estado
            CHECK
            (
                Estado IN
                (
                    'Disponible',
                    'Mantenimiento',
                    'FueraDeServicio'
                )
            )
    );

    PRINT 'Tabla Autobus creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Autobus ya existe.';
END;
GO


/* ============================================================
   5. TABLA RUTA
   ============================================================ */

IF OBJECT_ID(N'dbo.Ruta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ruta
    (
        IdRuta INT IDENTITY(1,1) NOT NULL,

        Codigo VARCHAR(20) NOT NULL,

        Nombre NVARCHAR(100) NOT NULL,

        Origen NVARCHAR(100) NOT NULL,

        Destino NVARCHAR(100) NOT NULL,

        Descripcion NVARCHAR(250) NULL,

        DistanciaKm DECIMAL(8,2) NULL,

        DuracionEstimadaMinutos SMALLINT NULL,

        EstaActiva BIT NOT NULL
            CONSTRAINT DF_Ruta_EstaActiva
            DEFAULT (1),

        FechaCreacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_Ruta_FechaCreacion
            DEFAULT (SYSDATETIME()),

        FechaModificacion DATETIME2(0) NULL,

        CONSTRAINT PK_Ruta
            PRIMARY KEY (IdRuta),

        CONSTRAINT UQ_Ruta_Codigo
            UNIQUE (Codigo),

        CONSTRAINT CK_Ruta_DistanciaKm
            CHECK
            (
                DistanciaKm IS NULL
                OR DistanciaKm > 0
            ),

        CONSTRAINT CK_Ruta_DuracionEstimadaMinutos
            CHECK
            (
                DuracionEstimadaMinutos IS NULL
                OR DuracionEstimadaMinutos > 0
            )
    );

    PRINT 'Tabla Ruta creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Ruta ya existe.';
END;
GO


/* ============================================================
   6. TABLA USUARIO
   ============================================================ */

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario
    (
        IdUsuario INT IDENTITY(1,1) NOT NULL,

        NombreUsuario NVARCHAR(50) NOT NULL,

        ContrasenaHash VARCHAR(255) NOT NULL,

        NombreCompleto NVARCHAR(120) NOT NULL,

        IdRol INT NOT NULL,

        EstaActivo BIT NOT NULL
            CONSTRAINT DF_Usuario_EstaActivo
            DEFAULT (1),

        DebeCambiarContrasena BIT NOT NULL
            CONSTRAINT DF_Usuario_DebeCambiarContrasena
            DEFAULT (1),

        FechaCreacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_Usuario_FechaCreacion
            DEFAULT (SYSDATETIME()),

        FechaUltimoAcceso DATETIME2(0) NULL,

        CONSTRAINT PK_Usuario
            PRIMARY KEY (IdUsuario),

        CONSTRAINT UQ_Usuario_NombreUsuario
            UNIQUE (NombreUsuario),

        CONSTRAINT FK_Usuario_Rol
            FOREIGN KEY (IdRol)
            REFERENCES dbo.Rol(IdRol)
    );

    PRINT 'Tabla Usuario creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Usuario ya existe.';
END;
GO


/* ============================================================
   7. TABLA ASIGNACION
   ============================================================ */

IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asignacion
    (
        IdAsignacion INT IDENTITY(1,1) NOT NULL,

        IdChofer INT NOT NULL,

        IdAutobus INT NOT NULL,

        IdRuta INT NOT NULL,

        IdUsuario INT NOT NULL,

        FechaHoraInicio DATETIME2(0) NOT NULL,

        FechaHoraFin DATETIME2(0) NULL,

        Estado VARCHAR(15) NOT NULL
            CONSTRAINT DF_Asignacion_Estado
            DEFAULT ('Activa'),

        Observaciones NVARCHAR(500) NULL,

        FechaCreacion DATETIME2(0) NOT NULL
            CONSTRAINT DF_Asignacion_FechaCreacion
            DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Asignacion
            PRIMARY KEY (IdAsignacion),

        CONSTRAINT FK_Asignacion_Chofer
            FOREIGN KEY (IdChofer)
            REFERENCES dbo.Chofer(IdChofer),

        CONSTRAINT FK_Asignacion_Autobus
            FOREIGN KEY (IdAutobus)
            REFERENCES dbo.Autobus(IdAutobus),

        CONSTRAINT FK_Asignacion_Ruta
            FOREIGN KEY (IdRuta)
            REFERENCES dbo.Ruta(IdRuta),

        CONSTRAINT FK_Asignacion_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT CK_Asignacion_Estado
            CHECK
            (
                Estado IN
                (
                    'Activa',
                    'Finalizada',
                    'Cancelada'
                )
            ),

        CONSTRAINT CK_Asignacion_FechaHoraFin
            CHECK
            (
                FechaHoraFin IS NULL
                OR FechaHoraFin >= FechaHoraInicio
            ),

        CONSTRAINT CK_Asignacion_EstadoFechaFin
            CHECK
            (
                (
                    Estado = 'Activa'
                    AND FechaHoraFin IS NULL
                )
                OR
                (
                    Estado IN ('Finalizada', 'Cancelada')
                    AND FechaHoraFin IS NOT NULL
                )
            )
    );

    PRINT 'Tabla Asignacion creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Asignacion ya existe.';
END;
GO


/* ============================================================
   8. TABLA HISTORIAL ASIGNACION
   ============================================================ */

IF OBJECT_ID(N'dbo.HistorialAsignacion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistorialAsignacion
    (
        IdHistorialAsignacion INT IDENTITY(1,1) NOT NULL,

        IdAsignacion INT NOT NULL,

        IdUsuario INT NOT NULL,

        EstadoAnterior VARCHAR(15) NULL,

        EstadoNuevo VARCHAR(15) NOT NULL,

        Observacion NVARCHAR(500) NULL,

        FechaCambio DATETIME2(0) NOT NULL
            CONSTRAINT DF_HistorialAsignacion_FechaCambio
            DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_HistorialAsignacion
            PRIMARY KEY (IdHistorialAsignacion),

        CONSTRAINT FK_HistorialAsignacion_Asignacion
            FOREIGN KEY (IdAsignacion)
            REFERENCES dbo.Asignacion(IdAsignacion),

        CONSTRAINT FK_HistorialAsignacion_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT CK_HistorialAsignacion_EstadoAnterior
            CHECK
            (
                EstadoAnterior IS NULL
                OR EstadoAnterior IN
                (
                    'Activa',
                    'Finalizada',
                    'Cancelada'
                )
            ),

        CONSTRAINT CK_HistorialAsignacion_EstadoNuevo
            CHECK
            (
                EstadoNuevo IN
                (
                    'Activa',
                    'Finalizada',
                    'Cancelada'
                )
            )
    );

    PRINT 'Tabla HistorialAsignacion creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La tabla HistorialAsignacion ya existe.';
END;
GO


/* ============================================================
   9. ÍNDICE DE USUARIO POR ROL
   ============================================================ */

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Usuario_IdRol'
      AND object_id = OBJECT_ID(N'dbo.Usuario')
)
BEGIN
    CREATE INDEX IX_Usuario_IdRol
        ON dbo.Usuario(IdRol);

    PRINT 'Indice IX_Usuario_IdRol creado correctamente.';
END
ELSE
BEGIN
    PRINT 'Indice IX_Usuario_IdRol ya existe o la tabla no esta disponible.';
END;
GO


/* ============================================================
   10. ÍNDICES GENERALES DE ASIGNACION
   ============================================================ */

IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Asignacion_IdChofer_FechaCreacion'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE INDEX IX_Asignacion_IdChofer_FechaCreacion
        ON dbo.Asignacion(IdChofer, FechaCreacion DESC);

    PRINT 'Indice IX_Asignacion_IdChofer_FechaCreacion creado.';
END;
GO


IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Asignacion_IdAutobus_FechaCreacion'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE INDEX IX_Asignacion_IdAutobus_FechaCreacion
        ON dbo.Asignacion(IdAutobus, FechaCreacion DESC);

    PRINT 'Indice IX_Asignacion_IdAutobus_FechaCreacion creado.';
END;
GO


IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Asignacion_IdRuta_FechaCreacion'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE INDEX IX_Asignacion_IdRuta_FechaCreacion
        ON dbo.Asignacion(IdRuta, FechaCreacion DESC);

    PRINT 'Indice IX_Asignacion_IdRuta_FechaCreacion creado.';
END;
GO


IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Asignacion_IdUsuario_FechaCreacion'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE INDEX IX_Asignacion_IdUsuario_FechaCreacion
        ON dbo.Asignacion(IdUsuario, FechaCreacion DESC);

    PRINT 'Indice IX_Asignacion_IdUsuario_FechaCreacion creado.';
END;
GO


/* ============================================================
   11. ÍNDICES ÚNICOS FILTRADOS
       PROTECCIÓN DE ASIGNACIONES ACTIVAS
   ============================================================ */


/* ------------------------------------------------------------
   CHOFER
   ------------------------------------------------------------ */

IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Asignacion_Chofer_Activa'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE UNIQUE INDEX UX_Asignacion_Chofer_Activa
        ON dbo.Asignacion(IdChofer)
        WHERE Estado = 'Activa';

    PRINT 'Indice UX_Asignacion_Chofer_Activa creado.';
END;
GO


/* ------------------------------------------------------------
   AUTOBUS
   ------------------------------------------------------------ */

IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Asignacion_Autobus_Activa'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE UNIQUE INDEX UX_Asignacion_Autobus_Activa
        ON dbo.Asignacion(IdAutobus)
        WHERE Estado = 'Activa';

    PRINT 'Indice UX_Asignacion_Autobus_Activa creado.';
END;
GO


/* ------------------------------------------------------------
   RUTA
   ------------------------------------------------------------ */

IF OBJECT_ID(N'dbo.Asignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Asignacion_Ruta_Activa'
      AND object_id = OBJECT_ID(N'dbo.Asignacion')
)
BEGIN
    CREATE UNIQUE INDEX UX_Asignacion_Ruta_Activa
        ON dbo.Asignacion(IdRuta)
        WHERE Estado = 'Activa';

    PRINT 'Indice UX_Asignacion_Ruta_Activa creado.';
END;
GO


/* ============================================================
   12. ÍNDICES DE HISTORIAL
   ============================================================ */

IF OBJECT_ID(N'dbo.HistorialAsignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_HistorialAsignacion_IdAsignacion_FechaCambio'
      AND object_id = OBJECT_ID(N'dbo.HistorialAsignacion')
)
BEGIN
    CREATE INDEX IX_HistorialAsignacion_IdAsignacion_FechaCambio
        ON dbo.HistorialAsignacion
        (
            IdAsignacion,
            FechaCambio DESC
        );

    PRINT 'Indice IX_HistorialAsignacion_IdAsignacion_FechaCambio creado.';
END;
GO


IF OBJECT_ID(N'dbo.HistorialAsignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_HistorialAsignacion_IdUsuario_FechaCambio'
      AND object_id = OBJECT_ID(N'dbo.HistorialAsignacion')
)
BEGIN
    CREATE INDEX IX_HistorialAsignacion_IdUsuario_FechaCambio
        ON dbo.HistorialAsignacion
        (
            IdUsuario,
            FechaCambio DESC
        );

    PRINT 'Indice IX_HistorialAsignacion_IdUsuario_FechaCambio creado.';
END;
GO


IF OBJECT_ID(N'dbo.HistorialAsignacion', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_HistorialAsignacion_FechaCambio'
      AND object_id = OBJECT_ID(N'dbo.HistorialAsignacion')
)
BEGIN
    CREATE INDEX IX_HistorialAsignacion_FechaCambio
        ON dbo.HistorialAsignacion(FechaCambio DESC);

    PRINT 'Indice IX_HistorialAsignacion_FechaCambio creado.';
END;
GO


/* ============================================================
   13. DATOS INICIALES - ROLES
   ============================================================ */

IF OBJECT_ID(N'dbo.Rol', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM dbo.Rol
    WHERE Nombre = N'Administrador'
)
BEGIN
    INSERT INTO dbo.Rol
    (
        Nombre,
        Descripcion
    )
    VALUES
    (
        N'Administrador',
        N'Usuario con permisos para administrar usuarios, recursos y operaciones del sistema.'
    );

    PRINT 'Rol Administrador insertado.';
END
ELSE
BEGIN
    PRINT 'El rol Administrador ya existe.';
END;
GO


IF OBJECT_ID(N'dbo.Rol', N'U') IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM dbo.Rol
    WHERE Nombre = N'Operador'
)
BEGIN
    INSERT INTO dbo.Rol
    (
        Nombre,
        Descripcion
    )
    VALUES
    (
        N'Operador',
        N'Usuario encargado de gestionar la operacion diaria, las asignaciones y el estado operativo de la flota.'
    );

    PRINT 'Rol Operador insertado.';
END
ELSE
BEGIN
    PRINT 'El rol Operador ya existe.';
END;
GO


/* ============================================================
   14. VERIFICACIÓN FINAL
   ============================================================ */

PRINT '';
PRINT '============================================================';
PRINT 'ControlAutobusesDB';
PRINT 'Estructura de base de datos procesada correctamente.';
PRINT '============================================================';
GO