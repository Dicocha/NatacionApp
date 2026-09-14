namespace NatacionApp.ViewModels;

public class AdminHomeViewModel
{
    public int Mes { get; set; } = DateTime.Today.Month;
    public int Anio { get; set; } = DateTime.Today.Year;
    public List<HomeUsuarioItem> Usuarios { get; set; } = new();
    public List<HomeEntrenadorItem> Entrenadores { get; set; } = new();
}

public class HomeUsuarioItem
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int? Edad { get; set; }
    public string ContactoEmergencia { get; set; } = string.Empty;
    public string? TelefonoEmergencia { get; set; }
    public bool AlDia { get; set; }
}

public class HomeEntrenadorItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Contrato { get; set; } = string.Empty;
    public List<string> Horarios { get; set; } = new();
}