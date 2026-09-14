using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.ViewModels;

namespace NatacionApp.Services;

public class ResultadoRegistro
{
    public bool Exito { get; set; }
    public List<string> Errores { get; set; } = new();
    public int? PersonaId { get; set; }
}

public class PersonaRegistrationService
{
    private readonly NatacionDbContext _context;
    private readonly HorarioService _horarioService;

    public PersonaRegistrationService(NatacionDbContext context, HorarioService horarioService)
    {
        _context = context;
        _horarioService = horarioService;
    }

    public async Task<ResultadoRegistro> CrearUsuarioAsync(UsuarioViewModel model, Action<Usuario>? preparar = null)
    {
        var problema = await ValidarHorariosAsync(model);
        if (problema != null) return problema;

        if (await _context.Usuarios.AnyAsync(u => u.Email == model.Email))
        {
            return new ResultadoRegistro
            {
                Errores = { "Ya existe un usuario con ese correo electrónico." }
            };
        }

        var usuario = new Usuario
        {
            Nombre = model.Nombre,
            Email = model.Email,
            Telefono = TelefonoHelper.NormalizarTelefono(model.Telefono),
            FechaNacimiento = model.FechaNacimiento,
            ContactoEmergencia = model.ContactoEmergencia,
            TelefonoEmergencia = TelefonoHelper.NormalizarTelefono(model.TelefonoEmergencia),
            FechaRegistro = DateTime.Now,
            EmailVerificado = true
        };

        preparar?.Invoke(usuario);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        await AsignarHorariosAsync(usuario.Id, PersonaTipo.Usuario, model.HorariosSeleccionados);

        return new ResultadoRegistro { Exito = true, PersonaId = usuario.Id };
    }

    public async Task<ResultadoRegistro> CrearEntrenadorAsync(EntrenadorViewModel model)
    {
        if (!model.RangosHorarios.Any(r => r.Seleccionado))
        {
            return new ResultadoRegistro
            {
                Errores = { "Debes seleccionar al menos un día de clase." }
            };
        }

        var (horarioIds, errores) = await _horarioService.ExpandirRangosHorarioIdsAsync(model.RangosHorarios);

        if (errores.Count > 0)
        {
            return new ResultadoRegistro { Errores = errores };
        }

        if (await _context.Entrenadores.AnyAsync(e => e.Email == model.Email))
        {
            return new ResultadoRegistro
            {
                Errores = { "Ya existe un entrenador con ese correo electrónico." }
            };
        }

        if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
        {
            return new ResultadoRegistro
            {
                Errores = { "Debes indicar el usuario de acceso y la contraseña para el entrenador." }
            };
        }

        if (await ExisteUsernameAsync(model.Username))
        {
            return new ResultadoRegistro
            {
                Errores = { "Ya existe un usuario de acceso con ese nombre." }
            };
        }

        var entrenador = new Entrenador
        {
            Nombre = model.Nombre,
            Email = model.Email,
            Telefono = TelefonoHelper.NormalizarTelefono(model.Telefono),
            Contrato = model.Contrato.Value
        };
        _context.Entrenadores.Add(entrenador);
        await _context.SaveChangesAsync();

        _context.UsuariosSistema.Add(new UsuarioSistema
        {
            Username = model.Username.Trim(),
            PasswordHash = SeedData.HashPassword(model.Password),
            Rol = RolUsuario.Entrenador,
            EntrenadorId = entrenador.Id
        });
        await _context.SaveChangesAsync();

        await AsignarHorarioIdsAsync(entrenador.Id, PersonaTipo.Entrenador, horarioIds);

        return new ResultadoRegistro { Exito = true, PersonaId = entrenador.Id };
    }

    public async Task<bool> ExisteUsernameAsync(string username)
    {
        var normalizado = username.Trim();
        if (string.IsNullOrWhiteSpace(normalizado)) return false;
        return await _context.UsuariosSistema.AnyAsync(u => u.Username == normalizado);
    }

    public async Task AsignarHorarioIdsAsync(int personaId, PersonaTipo tipo, List<int> horarioIds)
    {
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

    public async Task AsignarHorariosAsync(int personaId, PersonaTipo tipo, IEnumerable<FilaHorarioViewModel> filas)
    {
        var (horarioIds, _) = await _horarioService.ResolverHorariosAsync(filas);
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

    private async Task<ResultadoRegistro?> ValidarHorariosAsync(HorarioSelectionViewModel model)
    {
        if (model.HorariosSeleccionados.Count is < 1 or > 3)
        {
            return new ResultadoRegistro
            {
                Errores = { "Debes seleccionar entre 1 y 3 clases por semana." }
            };
        }

        var (ids, invalidas) = await _horarioService.ResolverHorariosAsync(model.HorariosSeleccionados);

        if (invalidas.Count > 0 || ids.Count is < 1 or > 3)
        {
            return new ResultadoRegistro
            {
                Errores = { "Uno o más horarios seleccionados no son válidos para la combinación de día, hora y modalidad elegida." }
            };
        }

        return null;
    }
}