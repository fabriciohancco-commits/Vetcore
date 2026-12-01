using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;

namespace VetCare.Application.Services;

public sealed partial class PropietarioService
{
    private readonly IRepository<Propietario> _repository;

    public PropietarioService(IRepository<Propietario> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Propietario>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<Propietario?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CrearAsync(
        Propietario propietario,
        CancellationToken cancellationToken = default)
    {
        await _repository.AddAsync(propietario, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(
        Propietario propietario,
        CancellationToken cancellationToken = default)
    {
        _repository.Update(propietario);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(
        Propietario propietario,
        CancellationToken cancellationToken = default)
    {
        _repository.Delete(propietario);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Propietario>> BuscarAsync(
        string termino,
        CancellationToken cancellationToken = default)
    {
        var propietarios = await _repository.GetAllAsync(cancellationToken);

        return propietarios
            .Where(p =>
                p.Nombres.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                p.Apellidos.Contains(termino, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}