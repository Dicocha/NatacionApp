namespace NatacionApp.Models;

public class Recuperacion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime FechaOriginalFalta { get; set; }
    public DateTime FechaRecuperacion { get; set; }
    public int MesFaltado { get; set; }
    public int AnioFaltado { get; set; }
    public bool Confirmada { get; set; }
}
