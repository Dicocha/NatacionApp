using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.Services;
using NatacionApp.ViewModels;

namespace NatacionApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly NatacionDbContext _context;

    public HomeController(ILogger<HomeController> logger, NatacionDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated ?? false)
        {
            if (User.IsInRole("Admin"))
            {
                var hoy = DateTime.Today;

                var usuarios = await _context.Usuarios
                    .Include(u => u.MesesCancelados)
                    .OrderBy(u => u.Nombre)
                    .ToListAsync();

                var modelo = new AdminHomeViewModel
                {
                    Mes = hoy.Month,
                    Anio = hoy.Year,
                    Usuarios = usuarios.Select(u =>
                    {
                        var filaAlDia = u.MesesCancelados
                            .FirstOrDefault(m => m.Mes == hoy.Month);
                        return new HomeUsuarioItem
                        {
                            UsuarioId = u.Id,
                            Nombre = u.Nombre,
                            Telefono = u.Telefono,
                            Edad = u.Edad,
                            ContactoEmergencia = PrimerNombre(u.ContactoEmergencia),
                            TelefonoEmergencia = u.TelefonoEmergencia,
                            AlDia = filaAlDia != null
                        };
                    }).ToList(),
                    Entrenadores = await CargarEntrenadoresAsync()
                };

                return View(modelo);
            }

            if (User.IsInRole("Entrenador"))
            {
                return RedirectToAction("ListaPorHorario", "Asistencia");
            }
        }

        return View();
    }

    private async Task<List<HomeEntrenadorItem>> CargarEntrenadoresAsync()
    {
        var entrenadores = await _context.Entrenadores
            .OrderBy(e => e.Nombre)
            .ToListAsync();

        var horarios = await _context.PersonasHorarios
            .Include(ph => ph.Horario)
            .Where(ph => ph.PersonaTipo == PersonaTipo.Entrenador)
            .ToListAsync();

        var horariosPorEntrenador = horarios
            .GroupBy(ph => ph.PersonaId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(ph => $"{ph.Horario.Dia} {ph.Horario.Hora.A12Horas()} - {ph.Horario.Modalidad}")
                    .OrderBy(h => h)
                    .ToList());

        return entrenadores.Select(e => new HomeEntrenadorItem
        {
            Id = e.Id,
            Nombre = e.Nombre,
            Telefono = e.Telefono,
            Contrato = e.Contrato.ToString(),
            Horarios = horariosPorEntrenador.TryGetValue(e.Id, out var hs) ? hs : new List<string>()
        }).ToList();
    }

    private static string PrimerNombre(string? nombreCompleto)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto)) return "No especificado";
        var partes = nombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length > 0 ? partes[0] : "No especificado";
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}