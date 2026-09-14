using System.ComponentModel.DataAnnotations;
using NatacionApp.Services;
using NatacionApp.Services.Validaciones;

namespace NatacionApp.ViewModels;

public class UsuarioViewModel : HorarioSelectionViewModel
{ 
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [RegularExpression(Validaciones.PatronNombreCompleto, ErrorMessage = "Debe ingresar un nombre completo válido (ej. Juan Pérez García o Juan Carlos Pérez García).")]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [RegularExpression(Validaciones.PatronEmail, ErrorMessage = "El email debe de tener un formato válido (ej. usuario@dominio.com).")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [DataType(DataType.PhoneNumber)]
    [Phone(ErrorMessage = "El teléfono no es válido.")]
    [RegularExpression(Validaciones.PatronTelefonoCR, ErrorMessage = "El teléfono debe contener 8 dígitos numéricos (ej. 88888888 o 8888-8888).")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    public int Edad
    {
        get
        {
            if (!FechaNacimiento.HasValue) return 0;
            var fecha = FechaNacimiento.Value;
            var hoy = DateTime.Today;
            var edad = hoy.Year - fecha.Year;
            if (fecha.Date > hoy.AddYears(-edad)) edad--;
            return edad < 0 ? 0 : edad;
        }
    }

    [Required(ErrorMessage = "El contacto de emergencia es obligatorio.")]
    [RegularExpression(Validaciones.PatronContractoEmergencia, ErrorMessage = "Debe ingresar un nombre completo válido (ej. Juan Pérez García o Juan Carlos Pérez García).")]
    [Display(Name = "Contacto de emergencia")]
    public string? ContactoEmergencia { get; set; }

    [Required(ErrorMessage = "El teléfono de emergencia es obligatorio.")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(Validaciones.PatronTelefonoCR, ErrorMessage = "El teléfono debe contener 8 dígitos numéricos (ej. 88888888 o 8888-8888).")]
    [Display(Name = "Teléfono de emergencia")]
    public string? TelefonoEmergencia { get; set; }

    [MustBeTrue(ErrorMessage = "Debes aceptar el reglamento de la academia.")]
    [Display(Name = "Acepto el reglamento de la academia")]
    public bool AceptaReglamento { get; set; }
}