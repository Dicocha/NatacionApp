namespace NatacionApp.Models;

public class Entrenador
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public ContratoEntrenador Contrato { get; set; }

    public ICollection<UsuarioSistema> UsuariosSistema { get; set; } = new List<UsuarioSistema>();
}
