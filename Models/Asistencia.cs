namespace NatacionApp.Models;

public class Asistencia
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public ModalidadActual ModalidadActual { get; set; }
    public EstadoAsistencia Estado { get; set; }
    public string? Observaciones { get; set; }
}
