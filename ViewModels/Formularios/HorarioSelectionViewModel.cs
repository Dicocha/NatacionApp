using NatacionApp.Models;
using System.ComponentModel.DataAnnotations;

namespace NatacionApp.ViewModels;

public class HorarioSelectionViewModel
{
    [Required (ErrorMessage = "Debe seleccionar al menos un horario.")]
    public List<FilaHorarioViewModel> HorariosSeleccionados { get; set; } = new();

    public List<Horario> HorariosDisponibles { get; set; } = new();
}