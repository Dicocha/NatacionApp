using System.ComponentModel.DataAnnotations;

namespace NatacionApp.ViewModels;

public class EditarEntrenadorViewModel : EntrenadorViewModel
{
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public override string? Password { get; set; }
}