
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;

namespace VetCare.Application.Services;

public class PropietarioService : IPropietarioService
{
    private readonly IApplicationDbContext _context;

    public PropietarioService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PropietarioDto>> ObtenerTodosAsync()
    {
        return await _context.Propietarios
            .AsNoTracking()
            .OrderBy(p => p.Apellidos)
            .ThenBy(p => p.Nombres)
            .Select(p => new PropietarioDto
            {
                Id = p.Id,
                Nombres = p.Nombres,
                Apellidos = p.Apellidos,
                Telefono = p.Telefono,
                Correo = p.Correo,
                Direccion = p.Direccion
            })
            .ToListAsync();
    }

    public async Task<PropietarioDto?> ObtenerPorIdAsync(int id)
    {
        return await _context.Propietarios
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PropietarioDto
            {
                Id = p.Id,
                Nombres = p.Nombres,
                Apellidos = p.Apellidos,
                Telefono = p.Telefono,
                Correo = p.Correo,
                Direccion = p.Direccion
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PropietarioDto> CrearAsync(
        PropietarioDto propietario)
    {
        var entidad = new Propietario
        {
            Nombres = propietario.Nombres,
            Apellidos = propietario.Apellidos,
            Telefono = propietario.Telefono,
            Correo = propietario.Correo,
            Direccion = propietario.Direccion
        };

        _context.Propietarios.Add(entidad);

        await _context.SaveChangesAsync();

        propietario.Id = entidad.Id;

        return propietario;
    }

    public async Task<bool> ActualizarAsync(
        int id,
        PropietarioDto propietario)
    {
        var entidad = await _context.Propietarios
            .FirstOrDefaultAsync(p => p.Id == id);

        if (entidad == null)
            return false;

        entidad.Nombres = propietario.Nombres;
        entidad.Apellidos = propietario.Apellidos;
        entidad.Telefono = propietario.Telefono;
        entidad.Correo = propietario.Correo;
        entidad.Direccion = propietario.Direccion;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var entidad = await _context.Propietarios
            .FirstOrDefaultAsync(p => p.Id == id);

        if (entidad == null)
            return false;

        _context.Propietarios.Remove(entidad);

        await _context.SaveChangesAsync();

        return true;
    }
}
