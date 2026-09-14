using NatacionApp.Models;

namespace NatacionApp.ViewModels;

public class FilaHorarioViewModel
{
    public int HorarioId { get; set; }
    public DiaSemana Dia { get; set; }
    public TimeSpan Hora { get; set; }
    public ModalidadPreferida Modalidad { get; set; }
}
