# Tickets de Mejoras — Academia de Natación

**Estado:** PENDIENTES DE APROBACIÓN (se implementarán solo tras aprobación del dueño del proyecto).

Cada ticket es una unidad ejecutable: contexto → alcance → criterios de aceptación.

---

## T-01 Sistema de verificación de email

### Contexto
- Al registrarse, `PersonaController.RegistroUsuarioPublico` ya genera el token (GUID, 24 h) y guarda `EmailVerificado=false`, `TokenVerificacion` y `FechaTokenExpira` (PersonaController.cs:69-75).
- `MockEmailService` solo imprime el token en consola/log, no envía un correo real ni construye el enlace.
- Las listas de clase ya excluyen usuarios con `EmailVerificado=false` (AsistenciaController.cs:52,228), **pero el panel admin NO filtra** (HomeController.cs:30-33 lista todos los usuarios).

### Flujo confirmado
1. (a) El usuario rellena `RegistroUsuarioPublico`.
2. (b) El usuario entra al link enviado a su correo para verificar la cuenta.
3. (c) El usuario aparece en el panel de administrador **solamente cuando se haya verificado**.

### Alcance
1. Endpoint `GET Account/Verificar(token)`:
   - Busca el `Usuario` por `TokenVerificacion`.
   - Valida que no haya expirado (`FechaTokenExpira` vs fecha actual).
   - Marca `EmailVerificado = true`, limpia `TokenVerificacion`/`FechaTokenExpira`.
   - Muestra vista de éxito.
2. Vistas de error: token inválido (no existe) y token expirado (ofrecer reenvío).
3. Construir enlace completo en el correo con `Url.Action("Verificar", "Account", new { token }, scheme)`.
   - Con el mock, loguear ese enlace completo para pruebas manuales.
4. Filtrar en `HomeController.Index`: el panel admin solo muestra usuarios con `EmailVerificado = true`.
5. (Opcional) Reenviar correo de verificación desde el panel admin o desde la vista de error de token expirado.
6. (Revisión implicada) Implementar un proveedor de correo real (`IEmailService`) y elegirlo por configuración, manteniendo el mock para desarrollo.

### Criterios de aceptación
- Registrarse por el formulario público → el enlace (con token) aparece en el log del mock.
- Abrir el enlace → el usuario queda `EmailVerificado=true` y aparece en el panel admin.
- Un usuario no verificado **no** aparece en el panel admin.
- Token inexistente → vista de error "link inválido".
- Token expirado (más de 24 h) → vista de error con opción de reenvío.

---

## T-02 Panel del entrenador: mostrar solo sus clases asignadas

### Contexto
- `HomeController.Index` redirige al rol Entrenador a `Asistencia/ListaPorHorario`, que actualmente muestra **todos** los horarios del día sin filtrar por el entrenador.
- El login ya agrega el claim `"EntrenadorId"` (AccountController.cs:58-61).
- Las clases asignadas a cada entrenador están en `PersonasHorarios` (`HorarioService.ObtenerFilasDePersonaAsync` ya existe).

### Alcance
1. En `AsistenciaController.ListaPorHorario` (GET), si el usuario está en rol Entrenador: filtrar `horariosDelDia` por los `PersonasHorarios` de su `EntrenadorId`.
2. Si un día no tiene clases asignadas → mostrar mensaje claro ("No tienes clases asignadas para este día...") en lugar de listas vacías.
3. Admin y demás roles siguen viendo todos los horarios, como hoy.
4. Decisión de vista: extender la misma `ListaPorHorario` con el filtro por rol (recomendado, evita duplicar vistas), en lugar de crear un panel separado.

### Criterios de aceptación
- Un entrenador solo ve los días/horas/modalidades que le fueron asignadas en `PersonasHorarios`.
- Al cambiar de día (filtro), se mantiene el filtro por sus asignaciones.
- El admin conserva el comportamiento actual.

---

## T-03 Auditoría de calidad del código (C# y JS) bajo estándares de la industria

### Contexto
- Revisión técnica del proyecto actual; **sin cambios de código**, solo reporte y recomendaciones.

### Alcance
1. Revisar Controladores, Servicios (`Services/`), ViewModels, Validaciones y el JS (`wwwroot/js/site.js` + JS inline en vistas).
2. Evaluar contra:
   - Principios SOLID.
   - Separación de responsabilidades (controllers delgados, servicios, ViewModels).
   - DRY y código duplicado.
   - Manejo correcto de `async/await`.
   - Validación del lado servidor vs lado cliente.
   - Seguridad (anti-forgery consistente, datos sensibles, magic strings).
   - Testabilidad.
3. **Explicar qué hace cada función de JS** del proyecto y documentar el porqué de cada una.
4. **Cómo hacer reutilizables los componentes de vistas**: analizar por qué/quién reutilizaría las vistas actuales (ej. `ListaPorHorario`, `_HorariosSelector`, `_PanelAdmin`) y proponer extraer partials/components (p.ej. convertir las tablas de `ListaPorHorario` en un partial modelo-tipado) con sus contratos de modelo.

### Entregable
- Reporte con hallazgos priorizados (crítico / medio / bajo), con archivo y línea.
- Propuesta de refactorización por hallazgo.
- Con aprobación posterior: generar tickets de remediación por hallazgo.

### Criterios de aceptación
- El reporte cubre al menos: arquitectura, SOLID, seguridad, async, JS (funciones documentadas) y reutilización de vistas.
- Cada hallazgo incluye ubicación concreta (archivo:línea) y una acción concreta propuesta.

---

## T-04 ListaPorHorario: color diferente por tabla según modalidad

### Contexto
- En `Asistencia/ListaPorHorario.cshtml`, cada grupo/horario se renderiza como una `card` por modalidad (Clases, HoraLibre, Aquafit, PreEquipo, Equipo), pero todas se ven igual.

### Alcance
1. Asignar un **color distinto a cada tabla/card según su `Modalidad`** (ej. `card-header` y/o borde con clase CSS propia de cada modalidad).
2. Definir las clases CSS (en `wwwroot/css/site.css`) de forma reutilizable, p.ej. `tabla-modalidad-clases`, `tabla-modalidad-horalibre`, `tabla-modalidad-aquafit`, `tabla-modalidad-preequipo`, `tabla-modalidad-equipo`.
3. Mantener legibilidad: el color debe diferenciarse por modalidad sin romper accesibilidad ni el texto del header.
4. Si se acepta T-02, el color debe seguir funcionando cuando la vista se filtra por entrenador (aplicar la clase por grupo, no por rol).

### Criterios de aceptación
- En un mismo día con varias modalidades, cada tabla/card se identifica visualmente con su modalidad a simple vista.
- La paleta es definida en CSS (no estilos inline repetidos).
- No cambia el flujo funcional ni el marcado de asistencia.