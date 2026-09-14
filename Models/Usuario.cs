namespace NatacionApp.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public int? Edad => FechaNacimiento.HasValue ? CalcularEdad(FechaNacimiento.Value) : null;
    public string? ContactoEmergencia { get; set; }
    public string? TelefonoEmergencia { get; set; }
    public bool EmailVerificado { get; set; } = false;
    public string? TokenVerificacion { get; set; }
    public DateTime? FechaTokenExpira { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    public ICollection<Recuperacion> Recuperaciones { get; set; } = new List<Recuperacion>();
    public ICollection<MesCancelado> MesesCancelados { get; set; } = new List<MesCancelado>();

    private static int CalcularEdad(DateTime fechaNacimiento)
    {
        var hoy = DateTime.Today;
        var edad = hoy.Year - fechaNacimiento.Year;
        if (fechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
        return edad < 0 ? 0 : edad;
    }
}
