namespace NatacionApp.Services.Interfaces;

public interface IEmailService
{
    Task<bool> EnviarEmailVerificacion(string email, string nombre, string token);
}
