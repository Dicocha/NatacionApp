using NatacionApp.Services.Interfaces;

namespace NatacionApp.Services;

/// <summary>
/// Servicio de correo SIMULADO: no envía emails reales, solo registra en consola/log.
/// </summary>
/// <remarks>
/// --- LO QUE YA ESTÁ IMPLEMENTADO ---
/// 1. Al registrarse, PersonaController.RegistroUsuarioPublico genera un token (GUID, 24 h),
///    guarda EmailVerificado=false + TokenVerificacion + FechaTokenExpira en el Usuario.
/// 2. Esta clase (mock) recibe (email, nombre, token) y lo imprime en consola/log.
/// 3. Las listas de clase (Asistencia.ListaPorHorario) ya excluyen usuarios con EmailVerificado=false.
///
/// --- LO QUE FALTA PARA ENVIAR EL CORREO DE VERIFICACIÓN DE VERDAD ---
/// 1. Implementar un proveedor de correo real (SMTP / un servicio de emails) que implemente
///    IEmailService.EnviarEmailVerificacion y envíe el mensaje al email del usuario.
///    El mock se mantiene como opción de desarrollo (p.ej. según configuración).
/// 2. El correo debe incluir un enlace de verificación completo (no solo el token),
///    construido con Url.Action("Verificar", "Account", new { token }, scheme) para que el
///    usuario lo pueda abrir desde su cliente de correo.
/// 3. Implementar el endpoint GET Account/Verificar que consuma ese enlace: busque el Usuario
///    por TokenVerificacion, valide que no haya expirado (FechaTokenExpira) contra la fecha actual,
///    marque EmailVerificado=true, limpie TokenVerificacion/FechaTokenExpira y muestre una vista de éxito.
///    Casos de error: token inexistente (inválido) y token expirado (ofrecer reenvío).
/// </remarks>
public class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task<bool> EnviarEmailVerificacion(string email, string nombre, string token)
    {
        _logger.LogWarning(
            "[MOCK EMAIL] Verificación enviada a {Email} ({Nombre}). Token: {Token}",
            email, nombre, token);

        Console.WriteLine($"=== EMAIL DE VERIFICACIÓN (MOCK) ===");
        Console.WriteLine($"Para: {email}");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Token: {token}");
        Console.WriteLine($"====================================");

        return Task.FromResult(true);
    }
}
