using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.ViewModels;

namespace NatacionApp.Services;

public class HorarioService
{
    private readonly NatacionDbContext _context;

    public HorarioService(NatacionDbContext context)
    {
        _context = context;
    }

    public async Task<List<Horario>> ObtenerHorariosAsync()
    {
        var horarios = await _context.Horarios.ToListAsync();
        return horarios
            .OrderBy(h => h.Dia)
            .ThenBy(h => h.Hora)
            .ToList();
    }

    public async Task<List<int>> ResolverHorarioIdsAsync(IEnumerable<FilaHorarioViewModel> filas)
    {
        var horarios = await _context.Horarios.ToListAsync();
        var ids = new List<int>();
        foreach (var fila in filas)
        {
            var match = horarios.FirstOrDefault(h =>
                h.Dia == fila.Dia &&
                h.Hora == fila.Hora &&
                h.Modalidad == fila.Modalidad);
            if (match != null && !ids.Contains(match.Id))
            {
                ids.Add(match.Id);
            }
        }
        return ids;
    }

    public async Task<(List<int> Ids, List<FilaHorarioViewModel> Invalidas)> ResolverHorariosAsync(
        IEnumerable<FilaHorarioViewModel> filas)
    {
        var horarios = await _context.Horarios.ToListAsync();
        var ids = new List<int>();
        var invalidas = new List<FilaHorarioViewModel>();
        foreach (var fila in filas)
        {
            var match = horarios.FirstOrDefault(h =>
                h.Dia == fila.Dia &&
                h.Hora == fila.Hora &&
                h.Modalidad == fila.Modalidad);
            if (match != null && !ids.Contains(match.Id))
            {
                ids.Add(match.Id);
            }
            else
            {
                invalidas.Add(fila);
            }
        }
        return (ids, invalidas);
    }

    public async Task<List<FilaHorarioViewModel>> ObtenerFilasDePersonaAsync(int personaId, PersonaTipo tipo)
    {
        var filas = await _context.PersonasHorarios
            .Where(ph => ph.PersonaId == personaId && ph.PersonaTipo == tipo)
            .Select(ph => new FilaHorarioViewModel
            {
                HorarioId = ph.HorarioId,
                Dia = ph.Horario.Dia,
                Hora = ph.Horario.Hora,
                Modalidad = ph.Horario.Modalidad
            })
            .ToListAsync();
        return filas
            .OrderBy(f => f.Dia)
            .ThenBy(f => f.Hora)
            .ToList();
    }

    public async Task<(List<int> Ids, List<string> Errores)> ExpandirRangosHorarioIdsAsync(
        IEnumerable<RangoHorarioEntrenadorViewModel> rangos)
    {
        var horarios = await _context.Horarios.ToListAsync();
        var ids = new List<int>();
        var errores = new List<string>();

        foreach (var r in rangos)
        {
            if (!r.Seleccionado) continue;

            if (!r.HoraInicio.HasValue || !r.HoraFin.HasValue)
            {
                errores.Add($"Debes indicar la hora de inicio y fin para el día {r.Dia}.");
                continue;
            }

            if (r.HoraFin < r.HoraInicio)
            {
                errores.Add($"La hora final no puede ser anterior a la inicial para el día {r.Dia}.");
                continue;
            }

            if (r.Modalidades.Count == 0)
            {
                errores.Add($"Debes seleccionar al menos una modalidad para el día {r.Dia}.");
                continue;
            }

            var matches = horarios
                .Where(h => h.Dia == r.Dia
                    && h.Hora >= r.HoraInicio.Value
                    && h.Hora <= r.HoraFin.Value
                    && r.Modalidades.Contains(h.Modalidad))
                .ToList();

            if (matches.Count == 0)
            {
                errores.Add($"No hay clases disponibles entre las horas indicadas para el día {r.Dia}.");
                continue;
            }

            foreach (var m in matches)
            {
                if (!ids.Contains(m.Id)) ids.Add(m.Id);
            }
        }

        return (ids, errores);
    }
}
