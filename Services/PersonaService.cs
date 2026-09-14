using Microsoft.EntityFrameworkCore;
using NatacionApp.Data;
using NatacionApp.Models;
using NatacionApp.Services.Interfaces;

namespace NatacionApp.Services;

public class PersonaService<T> : InterfacePersona<T> where T : class
{
    private readonly NatacionDbContext _context;

    public PersonaService(NatacionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> GetAll()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetById(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IEnumerable<T>> BuscarPorNombre(string termino)
    {
        if (string.IsNullOrWhiteSpace(termino)) return await GetAll();

        return await _context.Set<T>()
            .Where(e => EF.Property<string>(e, "Nombre").Contains(termino))
            .ToListAsync();
    }

    public async Task Create(T entity)
    {
        _context.Set<T>().Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> Update(T entity)
    {
        try
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task<bool> Delete(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity == null) return false;

        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
