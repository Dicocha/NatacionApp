NatacionApp - Sistema de Gestión para Academia de Natación

Descripción
Sistema de gestión integral para academia de natación desarrollado en ASP.NET Core MVC 8.0. CRUD de usuarios, control de asistencia por horario, sistema de recuperación de clases y gestión de meses cancelados.

Funcionalidades
- Registro público de alumnos con selección de modalidad (Clases, Hora Libre, Aquafit)
- Control de asistencia por día y hora (Lun/Mié/Vie y Sáb)
- Gestión de recuperaciones (máx. 2 clases por mes faltado)
- Control de meses cancelados (usuarios morosos no aparecen en listas de entrenador)
- Roles: Administrador y Entrenador con permisos diferenciados

Stack
- ASP.NET Core MVC 8.0
- Entity Framework Core + SQLite
- Autenticación por cookies
- BCrypt.Net para hashing de contraseñas

Credenciales por defecto
- Admin: admin / admin123

Ejecución
dotnet run
