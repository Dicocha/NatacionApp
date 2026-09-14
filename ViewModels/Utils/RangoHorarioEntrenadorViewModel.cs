using NatacionApp.Models;

namespace NatacionApp.ViewModels;

public class RangoHorarioEntrenadorViewModel
{
    public DiaSemana Dia { get; set; }
    public bool Seleccionado { get; set; }
    public TimeSpan? HoraInicio { get; set; }
    public TimeSpan? HoraFin { get; set; }
    public List<ModalidadPreferida> Modalidades { get; set; } = new();
}