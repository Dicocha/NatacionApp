# Academia de Natación - Sistema de Gestión



## Contexto del Proyecto

Sistema de gestión para academia de natación con 56 usuarios. CRUD de usuarios, control de asistencia por horario, sistema de recuperación de clases y gestión de meses cancelados.

## Stack Tecnológico

- ASP.NET Core MVC 8.0
- Entity Framework Core + SQLite
- Autenticación por cookies (sin Identity completa)
- Visual Studio 2026

## Estructura de Horarios

- **Lunes, Miércoles, Viernes:** 17:00, 18:00, 19:00 (1 hora por sesión)
- **Sábado:** 07:00, 08:00, 09:00 (1 hora por sesión)

## Modelos de Datos

### Usuario

- Id (int, PK)
- Nombre (string)
- Email (string, unique)
- Telefono (string)
- FechaNacimiento (DateTime)
- Edad (int, computed)
- ContactoEmergencia (string)
- TelefonoEmergencia (string)
- ModalidadPreferida (enum: Clases=1, HoraLibre=2, Aquafit=3)
- Activo (bool, default true)
- FechaRegistro (DateTime)

### Asistencia

- Id (int, PK)
- UsuarioId (int, FK → Usuario)
- Fecha (DateTime)
- Hora (TimeSpan)
- ModalidadActual (enum: Clases=1, HoraLibre=2, PreEquipo=3, Equipo=4, Aquafit=5)
- Estado (enum: Presente=1, Ausente=2, Recuperando=3)
- Observaciones (string, nullable)

### Recuperacion

- Id (int, PK)
- UsuarioId (int, FK → Usuario)
- FechaOriginalFalta (DateTime)
- FechaRecuperacion (DateTime)
- MesFaltado (int)
- AnioFaltado (int)
- Confirmada (bool)

### MesCancelado

- Id (int, PK)
- UsuarioId (int, FK → Usuario)
- Mes (int)
- Anio (int)
- Activo (bool)

### Entrenador (NO es usuario del sistema)

- Id (int, PK)
- Nombre (string)
- Email (string)
- Telefono (string)
- Activo (bool)

### UsuarioSistema (para login de Admin y Entrenadores)

- Id (int, PK)
- Username (string)
- PasswordHash (string)
- Rol (enum: Admin=1, Entrenador=2)
- EntrenadorId (int?, FK → Entrenador, nullable)

## Roles y Funcionalidades

### Público (sin login)

- Registro de usuarios (selecciona modalidad preferida)

### Entrenador (login requerido)

- Ver lista de usuarios por día y hora del sistema
- Marcar asistencia: Presente / Ausente / Recuperando
- Asignar modalidad: cambiar de Clases a Pre-equipo o Equipo
- Ver quiénes están recuperando

### Administrador (login requerido)

- CRUD completo de usuarios
- CRUD de entrenadores
- Marcar meses cancelados (usuarios cancelados no aparecen en listas)
- Ver asistencia del día
- Ver usuarios morosos (meses no pagados)

## Lógica de Recuperación

1. Un usuario que falta un mes completo puede recuperar
2. Máximo 2 recuperaciones por mes faltado
3. Ejemplo: Faltó Marzo 2026 → puede recuperar 2 clases en Marzo 2026
4. El admin marca el mes como cancelado → desaparece de listas de entrenador
5. Si el usuario paga, el admin desmarca y puede recuperar

## Lógica de Cancelación

- Admin selecciona usuarios que cancelaron el mes
- Esos usuarios NO aparecen en las listas de entrenadores
- Cuando pagan, admin los vuelve a activar

## Instrucciones de Implementación

1. Crear proyecto MVC con `dotnet new mvc`
2. Instalar paquetes: Microsoft.EntityFrameworkCore.Sqlite, Microsoft.EntityFrameworkCore.Tools
3. Crear DbContext y modelos
4. Configurar autenticación por cookies
5. Crear SeedData con admin por defecto (admin/admin123)
6. Implementar controladores en orden: Account → Entrenador → Admin
7. Crear vistas funcionales
8. Probar flujo completo
