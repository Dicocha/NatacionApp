using NatacionApp.Models;

namespace NatacionApp.ViewModels;

public class GrupoHorarioViewModel
{
    public int HorarioId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public string DiaSemana { get; set; } = string.Empty;
    public ModalidadPreferida Modalidad { get; set; }
    public List<UsuarioLineaViewModel> Usuarios { get; set; } = new();
}

public class UsuarioLineaViewModel
{
    public Usuario Usuario { get; set; } = new();
    public Asistencia? Asistencia { get; set; }
}
