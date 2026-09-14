namespace NatacionApp.Models;

public class PersonaHorario
{
    public int Id { get; set; }
    public int PersonaId { get; set; }
    public PersonaTipo PersonaTipo { get; set; }
    public int HorarioId { get; set; }
    public DateTime FechaInscripcion { get; set; } = DateTime.Now;

    public Horario Horario { get; set; } = null!;
}