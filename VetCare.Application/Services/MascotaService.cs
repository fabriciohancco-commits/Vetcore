using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;

namespace VetCare.Application.Services;

public sealed class MascotaService
{
    private readonly IRepository<Mascota> _repository;

    public MascotaService(IRepository<Mascota> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Mascota>> ObtenerTodasAsync(
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<Mascota?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CrearAsync(
        Mascota mascota,
        CancellationToken cancellationToken = default)
    {
        await _repository.AddAsync(mascota, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(
        Mascota mascota,
        CancellationToken cancellationToken = default)
    {
        _repository.Update(mascota);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(
        Mascota mascota,
        CancellationToken cancellationToken = default)
    {
        _repository.Delete(mascota);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Mascota>> BuscarPorEspecieAsync(
        string especie,
        CancellationToken cancellationToken = default)
    {
        var mascotas = await _repository.GetAllAsync(cancellationToken);

        return mascotas
            .Where(m => m.Especie.Contains(
                especie, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}