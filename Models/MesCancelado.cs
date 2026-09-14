namespace NatacionApp.Models;

public class MesCancelado
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public int Mes { get; set; }
}