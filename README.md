# Sistema de Control de Autobuses

Aplicación de escritorio desarrollada en **C# con Windows Forms (.NET Framework 4.8)** y **SQL Server** para gestionar choferes, autobuses, rutas, usuarios y asignaciones.

El proyecto utiliza **arquitectura multicapa**, **Repository Pattern**, **ADO.NET**, **procedimientos almacenados** y control de acceso por roles.


## Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Desarrollo de la aplicación |
| Windows Forms | Interfaz gráfica |
| .NET Framework 4.8 | Plataforma |
| Krypton Toolkit | Componentes visuales |
| SQL Server | Base de datos |
| ADO.NET | Acceso a datos |
| Git / GitHub | Control de versiones |


## Arquitectura

```text
Presentación
     │
     ▼
Controladores
     │
     ▼
Lógica de Negocio
     │
     ▼
Acceso a Datos
     │
     ▼
SQL Server
```

La solución está compuesta por:

```text
ControlAutobuses
│
├── ControlAutobuses.Presentacion
├── ControlAutobuses.Controladores
├── ControlAutobuses.LogicaNegocio
├── ControlAutobuses.AccesoDatos
├── ControlAutobuses.Entidades
├── Database
└── ControlAutobuses.slnx
```


## Patrón de diseño

El sistema utiliza **Repository Pattern** en la capa de acceso a datos.

Los repositorios encapsulan la comunicación con SQL Server y la ejecución de procedimientos almacenados, evitando que la lógica de negocio dependa directamente de ADO.NET.

Ejemplos:

```text
ChoferRepositorio
AutobusRepositorio
RutaRepositorio
UsuarioRepositorio
AsignacionRepositorio
HistorialAsignacionRepositorio
DashboardRepositorio
```


## Funcionalidades principales

- Autenticación de usuarios.
- Autorización por roles.
- Dashboard operativo.
- Gestión de choferes.
- Gestión de autobuses.
- Gestión de rutas.
- Gestión de usuarios.
- Creación, finalización y cancelación de asignaciones.
- Historial de asignaciones.
- Cambio y restablecimiento de contraseñas.
- Búsqueda y consulta de información.


## Roles

### Administrador

Puede gestionar:

- Choferes.
- Autobuses.
- Rutas.
- Usuarios.
- Asignaciones.

### Operador

Corresponde al usuario genérico definido en los requisitos del proyecto y está orientado principalmente a la gestión de asignaciones.


## Reglas de disponibilidad

Una asignación relaciona:

```text
Chofer + Autobús + Ruta
```

El sistema garantiza que:

- Un chofer no pueda pertenecer a más de una asignación activa.
- Un autobús no pueda pertenecer a más de una asignación activa.
- Una ruta no pueda tener más de una asignación activa.
- Los formularios de asignación muestren únicamente recursos disponibles.
- La disponibilidad se valide nuevamente antes de registrar la asignación.


## Base de datos

Base de datos utilizada:

```text
ControlAutobusesDB
```

Las operaciones de acceso a datos se realizan mediante **procedimientos almacenados**.

Los scripts SQL se encuentran en:

```text
Database
```

Entre los módulos con procedimientos almacenados se encuentran:

```text
Usuario
Rol
Chofer
Autobus
Ruta
Asignacion
HistorialAsignacion
Dashboard
```


## Capturas de pantalla

### Inicio de sesión

<img src="imagenes/login.png" alt="Inicio de sesión" width="800">

### Dashboard

<img src="imagenes/dashboard.png" alt="Dashboard" width="800">

### Choferes

<img src="imagenes/choferes.png" alt="Gestión de choferes" width="800">

### Autobuses

<img src="imagenes/autobuses.png" alt="Gestión de autobuses" width="800">

### Rutas

<img src="imagenes/rutas.png" alt="Gestión de rutas" width="800">

### Asignaciones

<img src="imagenes/asignaciones.png" alt="Gestión de asignaciones" width="800">

### Usuarios

<img src="imagenes/usuarios.png" alt="Gestión de usuarios" width="800">


## Cómo ejecutar el proyecto

### Requisitos

- Windows 10 u 11.
- Visual Studio 2026.
- .NET Framework 4.8.
- SQL Server.
- Acceso a NuGet.

### Pasos

1. Clonar el repositorio:

```bash
git clone https://github.com/ilfamilia/ControlAutobuses.git
```

2. Abrir:

```text
ControlAutobuses.slnx
```

3. Ejecutar los scripts incluidos en la carpeta `Database` para crear la base de datos y los procedimientos almacenados.

4. Verificar la cadena de conexión:

```text
Server=.;Database=ControlAutobusesDB;Integrated Security=True;
```

5. Restaurar los paquetes NuGet.

6. Establecer `ControlAutobuses.Presentacion` como proyecto de inicio si Visual Studio no lo selecciona automáticamente.

7. Compilar y ejecutar la solución.


## Autor

**Israel Liranzo**

Proyecto desarrollado para la asignatura **Programación II**.
