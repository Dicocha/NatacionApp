using System.ComponentModel.DataAnnotations;
using NatacionApp.Models;
using NatacionApp.Services.Validaciones;

namespace NatacionApp.ViewModels;

public class EntrenadorViewModel : HorarioSelectionViewModel
{
    public int Id { get; set; }

    public List<RangoHorarioEntrenadorViewModel> RangosHorarios { get; set; } = new();

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [RegularExpression(Validaciones.PatronNombreCompleto, ErrorMessage = "Debe ingresar un nombre completo válido (ej. Juan Pérez García o Juan Carlos Pérez García).")]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

[Required(ErrorMessage = "El email debe de tener un formato válido. Nombre@dominio.com")]
    [RegularExpression(Validaciones.PatronEmail, ErrorMessage = "El email debe de tener un formato válido (ej. usuario@dominio.com).")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(Validaciones.PatronTelefonoCR, ErrorMessage = "El teléfono debe contener 8 dígitos numéricos (ej. 88888888 o 8888-8888).")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El tipo de contrato es obligatorio.")]
    [Display(Name = "Contrato")]
    public ContratoEntrenador? Contrato { get; set; }

    [Required(ErrorMessage = "El usuario de acceso es obligatorio.")]
    [MinLength(3, ErrorMessage = "El usuario de acceso debe tener al menos 3 caracteres.")]
    [Display(Name = "Usuario de acceso")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public virtual string? Password { get; set; }
}