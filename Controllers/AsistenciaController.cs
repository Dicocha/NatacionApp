using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.ViewModels;

namespace NatacionApp.Controllers;

[Authorize(Roles = "Admin,Entrenador")]
public class AsistenciaController : Controller
{
    private readonly NatacionDbContext _context;

    public AsistenciaController(NatacionDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ListaPorHorario(DateTime? fecha, TimeSpan? hora, ModalidadPreferida? modalidad)
    {
        var hoy = (fecha ?? DateTime.Today).Date;

        var dia = hoy.DayOfWeek == DayOfWeek.Sunday
            ? DiaSemana.Domingo
            : (DiaSemana)((int)hoy.DayOfWeek);

        var horariosDelDia = await _context.Horarios
            .Where(h => h.Dia == dia)
            .ToListAsync();
        horariosDelDia = horariosDelDia
            .OrderBy(h => h.Hora)
            .ThenBy(h => h.Modalidad)
            .ToList();

        if (hora.HasValue)
        {
            horariosDelDia = horariosDelDia.Where(h => h.Hora == hora.Value).ToList();
        }
        if (modalidad.HasValue)
        {
            horariosDelDia = horariosDelDia.Where(h => h.Modalidad == modalidad.Value).ToList();
        }

        var grupos = new List<GrupoHorarioViewModel>();

        foreach (var horario in horariosDelDia)
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.MesesCancelados)
                .Where(u => u.EmailVerificado)
                .Where(u => _context.PersonasHorarios.Any(ph => ph.PersonaId == u.Id && ph.PersonaTipo == PersonaTipo.Usuario && ph.HorarioId == horario.Id))
                .Where(u => u.MesesCancelados.Any(m => m.Mes == hoy.Month))
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            var asistencias = await _context.Asistencias
                .Where(a => a.Fecha.Date == hoy && a.Hora == horario.Hora)
                .ToDictionaryAsync(a => a.UsuarioId, a => a);

            var usuariosView = usuarios.Select(u => new UsuarioLineaViewModel
            {
                Usuario = u,
                Asistencia = asistencias.TryGetValue(u.Id, out var asis) ? asis : null
            }).ToList();

            grupos.Add(new GrupoHorarioViewModel
            {
                HorarioId = horario.Id,
                Fecha = hoy,
                Hora = horario.Hora,
                DiaSemana = horario.Dia.ToString(),
                Modalidad = horario.Modalidad,
                Usuarios = usuariosView
            });
        }

        ViewData["Fecha"] = hoy;
        ViewData["Hora"] = hora;
        ViewData["Modalidad"] = modalidad;
        ViewData["HorariosDia"] = horariosDelDia
            .Select(h => h.Hora)
            .Distinct()
            .OrderBy(t => t)
            .ToList();
        ViewData["ModalidadesDia"] = horariosDelDia
            .Select(h => h.Modalidad)
            .Distinct()
            .OrderBy(m => m)
            .ToList();
        return View(grupos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarAsistencia(int usuarioId, TimeSpan hora, DateTime fecha, int estado, ModalidadActual modalidad, string? observaciones)
    {
        var asistencia = await _context.Asistencias
            .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Fecha.Date == fecha.Date && a.Hora == hora && a.ModalidadActual == modalidad);

        if (asistencia == null)
        {
            asistencia = new Asistencia
            {
                UsuarioId = usuarioId,
                Fecha = fecha.Date,
                Hora = hora,
                ModalidadActual = modalidad,
                Estado = (EstadoAsistencia)estado,
                Observaciones = observaciones
            };
            _context.Asistencias.Add(asistencia);
        }
        else
        {
            asistencia.Estado = (EstadoAsistencia)estado;
            asistencia.Observaciones = observaciones;
            asistencia.ModalidadActual = modalidad;
        }

        await _context.SaveChangesAsync();

        await GestionarRecuperacionAsync(usuarioId, fecha, estado);

        return RedirectToAction("ListaPorHorario", new { fecha });
    }

    private async Task GestionarRecuperacionAsync(int usuarioId, DateTime fecha, int estado)
    {
        if (estado != (int)EstadoAsistencia.Ausente) return;

        var totalPendientes = await _context.Recuperaciones
            .CountAsync(r => r.UsuarioId == usuarioId
                && r.MesFaltado == fecha.Month
                && r.AnioFaltado == fecha.Year
                && !r.Confirmada);

        if (totalPendientes >= 2) return;

        _context.Recuperaciones.Add(new Recuperacion
        {
            UsuarioId = usuarioId,
            FechaOriginalFalta = fecha.Date,
            FechaRecuperacion = fecha.Date,
            MesFaltado = fecha.Month,
            AnioFaltado = fecha.Year,
            Confirmada = false
        });
        await _context.SaveChangesAsync();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarModalidad(int usuarioId, ModalidadActual modalidad)
    {
        var usuario = await _context.Usuarios.FindAsync(usuarioId);
        if (usuario == null) return NotFound();

        var ultima = await _context.Asistencias
            .Where(a => a.UsuarioId == usuarioId)
            .OrderByDescending(a => a.Fecha)
            .FirstOrDefaultAsync();

        if (ultima != null)
        {
            ultima.ModalidadActual = modalidad;
        }
        else
        {
            var hoy = DateTime.Today;
            _context.Asistencias.Add(new Asistencia
            {
                UsuarioId = usuarioId,
                Fecha = hoy,
                Hora = TimeSpan.Zero,
                ModalidadActual = modalidad,
                Estado = EstadoAsistencia.Ausente
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("ListaPorHorario");
    }

    [HttpGet]
    public IActionResult Recuperaciones()
    {
        var recuperaciones = _context.Recuperaciones
            .Include(r => r.Usuario)
            .Where(r => !r.Confirmada)
            .OrderBy(r => r.Usuario!.Nombre)
            .ThenBy(r => r.FechaRecuperacion)
            .ToList();

        return View(recuperaciones);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarRecuperacion(int id)
    {
        var rec = await _context.Recuperaciones.FindAsync(id);
        if (rec != null)
        {
            rec.Confirmada = true;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Recuperaciones");
    }

    [HttpGet]
    public async Task<IActionResult> BuscarParaReponer(string? termino, int horarioId, DateTime fecha)
    {
        var dia = fecha.DayOfWeek == DayOfWeek.Sunday
            ? DiaSemana.Domingo
            : (DiaSemana)((int)fecha.DayOfWeek);

        if (termino == null) termino = string.Empty;
        termino = termino.Trim();

        if (termino.Length < 2)
        {
            return Json(new { usuarios = new List<object>() });
        }

        var usuarios = await _context.Usuarios
            .Where(u => u.EmailVerificado)
            .Where(u => u.Nombre.Contains(termino))
            .Where(u => u.Recuperaciones.Any(r => !r.Confirmada))
            .Where(u => u.MesesCancelados.Any(m => m.Mes == fecha.Month))
            .Where(u => !_context.PersonasHorarios.Any(ph =>
                ph.PersonaId == u.Id &&
                ph.PersonaTipo == PersonaTipo.Usuario &&
                ph.HorarioId == horarioId))
            .OrderBy(u => u.Nombre)
            .Select(u => new
            {
                u.Id,
                u.Nombre,
                u.Email,
                Pendientes = u.Recuperaciones.Count(r => !r.Confirmada)
            })
            .ToListAsync();

        return Json(new { usuarios });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarRecuperacionAClase(int usuarioId, int horarioId, DateTime fecha)
    {
        var horario = await _context.Horarios.FindAsync(horarioId);
        if (horario == null) return NotFound();

        fecha = fecha.Date;

        if (usuarioId == 0)
        {
            TempData["Mensaje"] = "Selecciona un resultado de la búsqueda.";
            return RedirectToAction("ListaPorHorario", new { fecha });
        }

        var pendiente = await _context.Recuperaciones
            .Where(r => r.UsuarioId == usuarioId && !r.Confirmada)
            .OrderBy(r => r.FechaOriginalFalta)
            .ThenBy(r => r.Id)
            .FirstOrDefaultAsync();

        if (pendiente == null)
        {
            TempData["Mensaje"] = "El usuario no tiene reposiciones pendientes.";
            return RedirectToAction("ListaPorHorario", new { fecha });
        }

        var consumidas = await _context.Recuperaciones.CountAsync(r =>
            r.UsuarioId == usuarioId &&
            r.MesFaltado == pendiente.MesFaltado &&
            r.AnioFaltado == pendiente.AnioFaltado &&
            r.Confirmada);

        if (consumidas >= 2)
        {
            TempData["Mensaje"] = "El usuario ya consumió las 2 reposiciones permitidas para ese mes.";
            return RedirectToAction("ListaPorHorario", new { fecha });
        }

        var modalidad = horario.Modalidad switch
        {
            ModalidadPreferida.HoraLibre => ModalidadActual.HoraLibre,
            ModalidadPreferida.Aquafit => ModalidadActual.Aquafit,
            ModalidadPreferida.PreEquipo => ModalidadActual.PreEquipo,
            ModalidadPreferida.Equipo => ModalidadActual.Equipo,
            _ => ModalidadActual.Clases
        };

        var asistencia = await _context.Asistencias
            .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Fecha.Date == fecha && a.Hora == horario.Hora);

        if (asistencia == null)
        {
            _context.Asistencias.Add(new Asistencia
            {
                UsuarioId = usuarioId,
                Fecha = fecha,
                Hora = horario.Hora,
                ModalidadActual = modalidad,
                Estado = EstadoAsistencia.Recuperando
            });
        }
        else
        {
            asistencia.Estado = EstadoAsistencia.Recuperando;
            asistencia.ModalidadActual = modalidad;
        }

        pendiente.Confirmada = true;
        pendiente.FechaRecuperacion = fecha;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Reposición aplicada: el usuario quedó como 'Recuperando' en la clase.";
        return RedirectToAction("ListaPorHorario", new { fecha });
    }
}
