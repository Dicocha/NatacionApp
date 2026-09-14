using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.Services;
using NatacionApp.Services.Interfaces;
using NatacionApp.ViewModels;

namespace NatacionApp.Controllers;

[Authorize(Roles = "Admin")]
public class PersonaController : Controller
{
    private readonly NatacionDbContext _context;
    private readonly InterfacePersona<Usuario> _usuarioService;
    private readonly InterfacePersona<Entrenador> _entrenadorService;
    private readonly PersonaRegistrationService _registroService;
    private readonly HorarioService _horarioService;
    private readonly IEmailService _emailService;

    public PersonaController(
        NatacionDbContext context,
        InterfacePersona<Usuario> usuarioService,
        InterfacePersona<Entrenador> entrenadorService,
        PersonaRegistrationService registroService,
        HorarioService horarioService,
        IEmailService emailService)
    {
        _context = context;
        _usuarioService = usuarioService;
        _entrenadorService = entrenadorService;
        _registroService = registroService;
        _horarioService = horarioService;
        _emailService = emailService;
    }

    private static readonly DiaSemana[] DiasClase =
        { DiaSemana.Lunes, DiaSemana.Miercoles, DiaSemana.Viernes, DiaSemana.Sabado };

    private async Task CargarHorariosAsync(HorarioSelectionViewModel model)
    {
        model.HorariosDisponibles = await _horarioService.ObtenerHorariosAsync();
    }

    // ============ REGISTRO PÚBLICO ============

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> RegistroUsuarioPublico()
    {
        var model = new UsuarioViewModel();
        await CargarHorariosAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> RegistroUsuarioPublico(UsuarioViewModel model)
    {
        await CargarHorariosAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var token = Guid.NewGuid().ToString("N");
        var resultado = await _registroService.CrearUsuarioAsync(model, usuario =>
        {
            usuario.EmailVerificado = false;
            usuario.TokenVerificacion = token;
            usuario.FechaTokenExpira = DateTime.Now.AddHours(24);
        });

        if (!resultado.Exito)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        await _emailService.EnviarEmailVerificacion(model.Email, model.Nombre, token);

        TempData["Mensaje"] = "Registro completado. Revisa tu correo para verificar tu cuenta.";
        return RedirectToAction("Index", "Home");
    }

    // ============ USUARIOS ============

    public async Task<IActionResult> CrearUsuario()
    {
        var model = new UsuarioViewModel();
        await CargarHorariosAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearUsuario(UsuarioViewModel model)
    {
        await CargarHorariosAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await _registroService.CrearUsuarioAsync(model);

        if (!resultado.Exito)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> EditarUsuario(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Asistencias)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (usuario == null) return NotFound();

        var horariosUsuario = await _horarioService.ObtenerFilasDePersonaAsync(id, PersonaTipo.Usuario);

        var model = new UsuarioViewModel
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
            FechaNacimiento = usuario.FechaNacimiento,
            ContactoEmergencia = usuario.ContactoEmergencia,
            TelefonoEmergencia = usuario.TelefonoEmergencia,
            HorariosSeleccionados = horariosUsuario
        };
        await CargarHorariosAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarUsuario(int id, UsuarioViewModel model)
    {
        if (id != model.Id) return NotFound();
        await CargarHorariosAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (horarioIds, invalidas) = await _horarioService.ResolverHorariosAsync(model.HorariosSeleccionados);

        if (invalidas.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Uno o más horarios seleccionados no son válidos para la combinación de día, hora y modalidad elegida.");
            return View(model);
        }

        var dbUsuario = await _context.Usuarios.FindAsync(id);
        if (dbUsuario == null) return NotFound();

        dbUsuario.Nombre = model.Nombre;
        dbUsuario.Email = model.Email;
        dbUsuario.Telefono = TelefonoHelper.NormalizarTelefono(model.Telefono);
        dbUsuario.FechaNacimiento = model.FechaNacimiento;
        dbUsuario.ContactoEmergencia = model.ContactoEmergencia;
        dbUsuario.TelefonoEmergencia = TelefonoHelper.NormalizarTelefono(model.TelefonoEmergencia);
        await _context.SaveChangesAsync();

        await ReemplazarHorariosAsync(id, PersonaTipo.Usuario, horarioIds);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        await EliminarPersonasHorariosAsync(id, PersonaTipo.Usuario);
        await _usuarioService.Delete(id);
        return RedirectToAction("Index", "Home");
    }

    // ============ ENTRENADORES ============

    public async Task<IActionResult> CrearEntrenador()
    {
        var model = new EntrenadorViewModel
        {
            RangosHorarios = DiasClase.Select(d => new RangoHorarioEntrenadorViewModel { Dia = d }).ToList()
        };
        await CargarHorariosAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearEntrenador(EntrenadorViewModel model)
    {
        await CargarHorariosAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await _registroService.CrearEntrenadorAsync(model);

        if (!resultado.Exito)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> EditarEntrenador(int id)
    {
        var entrenador = await _entrenadorService.GetById(id);
        if (entrenador == null) return NotFound();

        var usuarioSistema = await _context.UsuariosSistema
            .FirstOrDefaultAsync(u => u.EntrenadorId == id);

        var horariosEntrenador = await _horarioService.ObtenerFilasDePersonaAsync(id, PersonaTipo.Entrenador);

        var model = new EditarEntrenadorViewModel
        {
            Id = entrenador.Id,
            Nombre = entrenador.Nombre,
            Email = entrenador.Email,
            Telefono = entrenador.Telefono,
            Contrato = entrenador.Contrato,
            Username = usuarioSistema?.Username ?? string.Empty,
            RangosHorarios = DiasClase.Select(d =>
            {
                var filasDia = horariosEntrenador.Where(f => f.Dia == d).ToList();
                return new RangoHorarioEntrenadorViewModel
                {
                    Dia = d,
                    Seleccionado = filasDia.Count > 0,
                    HoraInicio = filasDia.Count > 0 ? filasDia.Min(f => f.Hora) : null,
                    HoraFin = filasDia.Count > 0 ? filasDia.Max(f => f.Hora) : null,
                    Modalidades = filasDia.Select(f => f.Modalidad).Distinct().ToList()
                };
            }).ToList()
        };
        await CargarHorariosAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarEntrenador(int id, EditarEntrenadorViewModel model)
    {
        if (id != model.Id) return NotFound();
        await CargarHorariosAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!model.RangosHorarios.Any(r => r.Seleccionado))
        {
            ModelState.AddModelError(string.Empty, "Debes seleccionar al menos un día de clase.");
            return View(model);
        }

        var (horarioIds, errores) = await _horarioService.ExpandirRangosHorarioIdsAsync(model.RangosHorarios);

        if (errores.Count > 0)
        {
            foreach (var error in errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        var dbEntrenador = await _context.Entrenadores.FindAsync(id);
        if (dbEntrenador == null) return NotFound();

        dbEntrenador.Nombre = model.Nombre;
        dbEntrenador.Email = model.Email;
        dbEntrenador.Telefono = TelefonoHelper.NormalizarTelefono(model.Telefono);
        dbEntrenador.Contrato = model.Contrato.Value;
        await _context.SaveChangesAsync();

        await GuardarCredencialesEntrenadorAsync(id, model);

        if (ModelState.ErrorCount > 0 || !ModelState.IsValid)
        {
            await CargarHorariosAsync(model);
            return View(model);
        }

        await ReemplazarHorariosAsync(id, PersonaTipo.Entrenador, horarioIds);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarEntrenador(int id)
    {
        await EliminarPersonasHorariosAsync(id, PersonaTipo.Entrenador);
        await _entrenadorService.Delete(id);
        return RedirectToAction("Index", "Home");
    }

    // ============ AUXILIARES ============

    private async Task GuardarCredencialesEntrenadorAsync(int entrenadorId, EntrenadorViewModel model)
    {
        var usuarioSistema = await _context.UsuariosSistema
            .FirstOrDefaultAsync(u => u.EntrenadorId == entrenadorId);

        if (usuarioSistema == null)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Debes indicar el usuario de acceso y la contraseña para el entrenador.");
                return;
            }

            if (await _registroService.ExisteUsernameAsync(model.Username))
            {
                ModelState.AddModelError(string.Empty, "Ya existe un usuario de acceso con ese nombre.");
                return;
            }

            _context.UsuariosSistema.Add(new UsuarioSistema
            {
                Username = model.Username.Trim(),
                PasswordHash = SeedData.HashPassword(model.Password),
                Rol = RolUsuario.Entrenador,
                EntrenadorId = entrenadorId
            });
            await _context.SaveChangesAsync();
            return;
        }

        if (string.IsNullOrWhiteSpace(model.Username))
        {
            ModelState.AddModelError(nameof(model.Username), "El usuario de acceso es obligatorio.");
            return;
        }

        if (await _context.UsuariosSistema.AnyAsync(u => u.Id != usuarioSistema.Id && u.Username == model.Username.Trim()))
        {
            ModelState.AddModelError(string.Empty, "Ya existe un usuario de acceso con ese nombre.");
            return;
        }

        usuarioSistema.Username = model.Username.Trim();
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            usuarioSistema.PasswordHash = SeedData.HashPassword(model.Password);
        }
        await _context.SaveChangesAsync();
    }

    private async Task ReemplazarHorariosAsync(int personaId, PersonaTipo tipo, List<int> horarioIds)
    {
        var actuales = await _context.PersonasHorarios
            .Where(ph => ph.PersonaId == personaId && ph.PersonaTipo == tipo)
            .ToListAsync();
        _context.PersonasHorarios.RemoveRange(actuales);
        await _context.SaveChangesAsync();

        foreach (var horarioId in horarioIds)
        {
            _context.PersonasHorarios.Add(new PersonaHorario
            {
                PersonaId = personaId,
                PersonaTipo = tipo,
                HorarioId = horarioId,
                FechaInscripcion = DateTime.Now
            });
        }
        await _context.SaveChangesAsync();
    }

    private async Task EliminarPersonasHorariosAsync(int personaId, PersonaTipo tipo)
    {
        var registros = await _context.PersonasHorarios
            .Where(ph => ph.PersonaId == personaId && ph.PersonaTipo == tipo)
            .ToListAsync();
        _context.PersonasHorarios.RemoveRange(registros);
        await _context.SaveChangesAsync();
    }
}