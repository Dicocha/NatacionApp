namespace NatacionApp.Models;

public class Horario
{
    public int Id { get; set; }
    public DiaSemana Dia { get; set; }
    public TimeSpan Hora { get; set; }
    public ModalidadPreferida Modalidad { get; set; }
    public int CapacidadMaxima { get; set; } = 20;

    public ICollection<PersonaHorario> PersonasHorarios { get; set; } = new List<PersonaHorario>();
}