using Microsoft.EntityFrameworkCore;
using NatacionApp.Models;

namespace NatacionApp.Data;

public static class SeedData
{
    public static void Initialize(NatacionDbContext context)
    {
        context.Database.Migrate();

        SeedUsuariosSistema(context);
        SeedHorarios(context);
        AsegurarHorariosPorModalidad(context);
        SeedEntrenadorHorarios(context);
        SeedClientes(context);
        CorregirTelefonos(context);
    }

    private static void SeedUsuariosSistema(NatacionDbContext context)
    {
        if (context.UsuariosSistema.Any()) return;

        var admin = new UsuarioSistema
        {
            Username = "admin",
            PasswordHash = HashPassword("admin123"),
            Rol = RolUsuario.Admin
        };
        context.UsuariosSistema.Add(admin);

        var entrenador = new Entrenador
        {
            Nombre = "Entrenador Principal",
            Email = "entrenador@natacion.com",
            Telefono = "60000000",
            Contrato = ContratoEntrenador.Planilla
        };
        context.Entrenadores.Add(entrenador);
        context.SaveChanges();

        var usuarioEntrenador = new UsuarioSistema
        {
            Username = "entrenador",
            PasswordHash = HashPassword("entrenador123"),
            Rol = RolUsuario.Entrenador,
            EntrenadorId = entrenador.Id
        };
        context.UsuariosSistema.Add(usuarioEntrenador);
        context.SaveChanges();
    }

    private static void SeedHorarios(NatacionDbContext context)
    {
        if (context.Horarios.Any()) return;

        var horarios = new List<Horario>
        {
            // Lunes - Clases (17:00, 18:00, 19:00)
            new() { Dia = DiaSemana.Lunes, Hora = new TimeSpan(17, 0, 0) },
            new() { Dia = DiaSemana.Lunes, Hora = new TimeSpan(18, 0, 0) },
            new() { Dia = DiaSemana.Lunes, Hora = new TimeSpan(19, 0, 0) },
            // Miércoles - Clases (17:00, 18:00, 19:00)
            new() { Dia = DiaSemana.Miercoles, Hora = new TimeSpan(17, 0, 0) },
            new() { Dia = DiaSemana.Miercoles, Hora = new TimeSpan(18, 0, 0) },
            new() { Dia = DiaSemana.Miercoles, Hora = new TimeSpan(19, 0, 0) },
            // Viernes - Clases (17:00, 18:00, 19:00)
            new() { Dia = DiaSemana.Viernes, Hora = new TimeSpan(17, 0, 0) },
            new() { Dia = DiaSemana.Viernes, Hora = new TimeSpan(18, 0, 0) },
            new() { Dia = DiaSemana.Viernes, Hora = new TimeSpan(19, 0, 0) },
            // Sábado (07:00, 08:00, 09:00)
            new() { Dia = DiaSemana.Sabado, Hora = new TimeSpan(7, 0, 0) },
            new() { Dia = DiaSemana.Sabado, Hora = new TimeSpan(8, 0, 0) },
            new() { Dia = DiaSemana.Sabado, Hora = new TimeSpan(9, 0, 0) },
        };

        context.Horarios.AddRange(horarios);
        context.SaveChanges();
    }

    private static void AsegurarHorariosPorModalidad(NatacionDbContext context)
    {
        var combinaciones = new (DiaSemana Dia, TimeSpan Hora)[]
        {
            (DiaSemana.Lunes, new TimeSpan(17, 0, 0)),
            (DiaSemana.Lunes, new TimeSpan(18, 0, 0)),
            (DiaSemana.Lunes, new TimeSpan(19, 0, 0)),
            (DiaSemana.Miercoles, new TimeSpan(17, 0, 0)),
            (DiaSemana.Miercoles, new TimeSpan(18, 0, 0)),
            (DiaSemana.Miercoles, new TimeSpan(19, 0, 0)),
            (DiaSemana.Viernes, new TimeSpan(17, 0, 0)),
            (DiaSemana.Viernes, new TimeSpan(18, 0, 0)),
            (DiaSemana.Viernes, new TimeSpan(19, 0, 0)),
            (DiaSemana.Sabado, new TimeSpan(7, 0, 0)),
            (DiaSemana.Sabado, new TimeSpan(8, 0, 0)),
            (DiaSemana.Sabado, new TimeSpan(9, 0, 0))
        };

        foreach (var (dia, hora) in combinaciones)
        {
            var existentes = context.Horarios
                .Where(h => h.Dia == dia && h.Hora == hora)
                .ToList();

            foreach (var viejo in existentes.Where(h => h.Modalidad == 0).ToList())
            {
                viejo.Modalidad = ModalidadPreferida.Clases;
            }
            context.SaveChanges();

            var actuales = context.Horarios
                .Where(h => h.Dia == dia && h.Hora == hora)
                .ToList();

            foreach (var modalidad in Enum.GetValues<ModalidadPreferida>())
            {
                if (!actuales.Any(h => h.Modalidad == modalidad))
                {
                    context.Horarios.Add(new Horario
                    {
                        Dia = dia,
                        Hora = hora,
                        Modalidad = modalidad
                    });
                }
            }
        }

        context.SaveChanges();
    }

    private static void SeedEntrenadorHorarios(NatacionDbContext context)
    {
        if (context.PersonasHorarios.Any(ph => ph.PersonaTipo == PersonaTipo.Entrenador)) return;

        var entrenador = context.Entrenadores.FirstOrDefault();
        var horario = context.Horarios.FirstOrDefault(h => h.Dia == DiaSemana.Lunes && h.Hora == new TimeSpan(17, 0, 0));
        if (entrenador == null || horario == null) return;

        context.PersonasHorarios.Add(new PersonaHorario
        {
            PersonaId = entrenador.Id,
            PersonaTipo = PersonaTipo.Entrenador,
            HorarioId = horario.Id,
            FechaInscripcion = DateTime.Now
        });
        context.SaveChanges();
    }

    private static void SeedClientes(NatacionDbContext context)
    {
        if (context.Usuarios.Any()) return;

        var horarios = context.Horarios.ToList();
        var ahora = DateTime.Now;
        var mesActual = ahora.Month;

        var lunes17 = horarios.First(h => h.Dia == DiaSemana.Lunes && h.Hora == new TimeSpan(17, 0, 0));
        var lunes18 = horarios.First(h => h.Dia == DiaSemana.Lunes && h.Hora == new TimeSpan(18, 0, 0));
        var miercoles18 = horarios.First(h => h.Dia == DiaSemana.Miercoles && h.Hora == new TimeSpan(18, 0, 0));
        var viernes17 = horarios.First(h => h.Dia == DiaSemana.Viernes && h.Hora == new TimeSpan(17, 0, 0));
        var sabado8 = horarios.First(h => h.Dia == DiaSemana.Sabado && h.Hora == new TimeSpan(8, 0, 0));

        var clientes = new List<(Usuario u, List<Horario> horarios, bool moroso)>
        {
            // Cliente al día, 3 clases (Lunes, Miércoles, Viernes)
            (new Usuario
            {
                Nombre = "Diego Coto Chaves",
                Email = "diego.coto@correo.com",
                Telefono = "60123456",
                FechaNacimiento = new DateTime(1990, 5, 12),
                ContactoEmergencia = "María Chaves",
                TelefonoEmergencia = "60123456",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-6)
            }, new List<Horario> { lunes17, miercoles18, viernes17 }, false),

            // Cliente al día, 2 clases
            (new Usuario
            {
                Nombre = "María Fernanda Solano",
                Email = "maria.solano@correo.com",
                Telefono = "60234567",
                FechaNacimiento = new DateTime(1985, 11, 3),
                ContactoEmergencia = "José Solano",
                TelefonoEmergencia = "60234567",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-3)
            }, new List<Horario> { lunes18, viernes17 }, false),

            // Cliente al día, 1 clase
            (new Usuario
            {
                Nombre = "Carlos Alberto Mora",
                Email = "carlos.mora@correo.com",
                Telefono = "60345678",
                FechaNacimiento = new DateTime(2000, 2, 25),
                ContactoEmergencia = "Ana Mora",
                TelefonoEmergencia = "60345678",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-1)
            }, new List<Horario> { sabado8 }, false),

            // Cliente MOROSO (mes actual cancelado)
            (new Usuario
            {
                Nombre = "Laura Isabel Vega",
                Email = "laura.vega@correo.com",
                Telefono = "60456789",
                FechaNacimiento = new DateTime(1995, 7, 19),
                ContactoEmergencia = "Pedro Vega",
                TelefonoEmergencia = "60456789",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-4)
            }, new List<Horario> { lunes17, miercoles18 }, true),

            // Cliente MOROSO (2 meses sin pagar)
            (new Usuario
            {
                Nombre = "Jorge Andrés Rojas",
                Email = "jorge.rojas@correo.com",
                Telefono = "60567890",
                FechaNacimiento = new DateTime(1988, 9, 30),
                ContactoEmergencia = "Rosa Rojas",
                TelefonoEmergencia = "60567890",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-8)
            }, new List<Horario> { viernes17, sabado8 }, true),

            // Cliente que dejó de asistir (verificado, con horario asignado)
            (new Usuario
            {
                Nombre = "Ana Cecilia Jimenez",
                Email = "ana.jimenez@correo.com",
                Telefono = "60678901",
                FechaNacimiento = new DateTime(1978, 3, 8),
                ContactoEmergencia = "Luis Jimenez",
                TelefonoEmergencia = "60678901",
                EmailVerificado = true,
                FechaRegistro = ahora.AddMonths(-12)
            }, new List<Horario> { miercoles18 }, false),

            // Cliente al día con email SIN verificar
            (new Usuario
            {
                Nombre = "Roberto Daniel Castro",
                Email = "roberto.castro@correo.com",
                Telefono = "60789012",
                FechaNacimiento = new DateTime(1999, 12, 1),
                ContactoEmergencia = "Gloria Castro",
                TelefonoEmergencia = "60789012",
                EmailVerificado = false,
                FechaRegistro = ahora.AddDays(-2)
            }, new List<Horario> { lunes18 }, false),
        };

        foreach (var (cliente, horariosCliente, esMoroso) in clientes)
        {
            context.Usuarios.Add(cliente);
            context.SaveChanges();

            foreach (var h in horariosCliente)
            {
                context.PersonasHorarios.Add(new PersonaHorario
                {
                    PersonaId = cliente.Id,
                    PersonaTipo = PersonaTipo.Usuario,
                    HorarioId = h.Id,
                    FechaInscripcion = cliente.FechaRegistro
                });
            }

            if (!esMoroso)
            {
                context.MesesCancelados.Add(new MesCancelado
                {
                    UsuarioId = cliente.Id,
                    Mes = mesActual
                });
            }
        }

        context.SaveChanges();
    }

    private static void CorregirTelefonos(NatacionDbContext context)
    {
        var modificado = false;

        foreach (var u in context.Usuarios)
        {
            var telefono = NormalizarTelefono(u.Telefono);
            if (telefono != u.Telefono)
            {
                u.Telefono = telefono;
                modificado = true;
            }

            var emergencia = NormalizarTelefono(u.TelefonoEmergencia);
            if (emergencia != u.TelefonoEmergencia)
            {
                u.TelefonoEmergencia = emergencia;
                modificado = true;
            }
        }

        foreach (var e in context.Entrenadores)
        {
            var telefono = NormalizarTelefono(e.Telefono);
            if (telefono != e.Telefono)
            {
                e.Telefono = telefono;
                modificado = true;
            }
        }

        if (modificado)
        {
            context.SaveChanges();
        }
    }

    private static string? NormalizarTelefono(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono)) return telefono;

        var digitos = new string(telefono.Where(char.IsDigit).ToArray());
        if (digitos.Length <= 8) return digitos;

        return digitos[..8];
    }

    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
