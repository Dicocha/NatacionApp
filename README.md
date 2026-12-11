NatacionApp - Sistema de Gestión para Academia de Natación

Descripción
Sistema de gestión integral para academia de natación desarrollado en ASP.NET Core MVC 8.0. CRUD de usuarios, control de asistencia por horario, sistema de recuperación de clases y gestión de meses cancelados.

Funcionalidades
- Registro público de alumnos con selección de modalidad (Clases, Hora Libre, Aquafit)
- Control de asistencia por día y hora (Lun/Mié/Vié y Sáb)
- Gestión de recuperaciones (máx. 2 clases por mes faltado)
- Control de meses cancelados (usuarios morosos no aparecen en listas de entrenador)
- Roles: Administrador y Entrenador con permisos diferenciados

Stack
- ASP.NET Core MVC 8.0
- Entity Framework Core + SQLite
- Autenticación por cookies
- BCrypt.Net para hashing de contraseñas

Configuración de administrador
Las credenciales de administrador se configuran en el entorno local y no se versionan. Definí los valores en appsettings.Development.json o mediante variables de entorno antes de ejecutar el proyecto.

Ejecución
dotnet run
