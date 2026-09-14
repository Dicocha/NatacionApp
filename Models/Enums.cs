namespace NatacionApp.Models;

public enum ModalidadPreferida
{
    Clases = 1,
    HoraLibre = 2,
    Aquafit = 3,
    PreEquipo = 4,
    Equipo = 5
}

public enum ModalidadActual
{
    Clases = 1,
    HoraLibre = 2,
    PreEquipo = 3,
    Equipo = 4,
    Aquafit = 5
}

public enum EstadoAsistencia
{
    Presente = 1,
    Ausente = 2,
    Recuperando = 3
}

public enum RolUsuario
{
    Admin = 1,
    Entrenador = 2,
    Usuario = 3
}

public enum ContratoEntrenador
{
    Planilla = 1,
    Sustitucion = 2
}

public enum PersonaTipo
{
    Usuario = 1,
    Entrenador = 2
}

public enum DiaSemana
{
    Lunes = 1,
    Martes = 2,
    Miercoles = 3,
    Jueves = 4,
    Viernes = 5,
    Sabado = 6,
    Domingo = 7
}
