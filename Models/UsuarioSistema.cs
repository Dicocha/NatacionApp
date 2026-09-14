namespace NatacionApp.Models;

public class UsuarioSistema
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public int? EntrenadorId { get; set; }
    public Entrenador? Entrenador { get; set; }
}
