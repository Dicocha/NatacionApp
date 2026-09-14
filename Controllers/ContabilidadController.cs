using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.ViewModels;

namespace NatacionApp.Controllers;

[Authorize(Roles = "Admin")]
public class ContabilidadController : Controller
{
    private readonly NatacionDbContext _context;

    public ContabilidadController(NatacionDbContext context)
    {
        _context = context;
    }

    // ============ COBROS ============

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarAlDia(int usuarioId, int mes)
    {
        var existe = await _context.MesesCancelados
            .AnyAsync(m => m.UsuarioId == usuarioId && m.Mes == mes);

        if (!existe)
        {
            _context.MesesCancelados.Add(new MesCancelado
            {
                UsuarioId = usuarioId,
                Mes = mes
            });
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", "Home");
    }
}