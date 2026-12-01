using VetCare.Application.Interfaces;
using Vetcare.Domain.Entities;
using VetCare.Domain.Entities;

namespace VetCare.Application.Services;

public sealed class MedicamentoService
{
    private readonly IRepository<Medicamento> _repository;

    public MedicamentoService(IRepository<Medicamento> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Medicamento>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<Medicamento?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CrearAsync(
        Medicamento medicamento,
        CancellationToken cancellationToken = default)
    {
        await _repository.AddAsync(medicamento, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(
        Medicamento medicamento,
        CancellationToken cancellationToken = default)
    {
        _repository.Update(medicamento);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(
        Medicamento medicamento,
        CancellationToken cancellationToken = default)
    {
        _repository.Delete(medicamento);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Medicamento>> BuscarPorNombreAsync(
        string termino,
        CancellationToken cancellationToken = default)
    {
        var medicamentos = await _repository.GetAllAsync(cancellationToken);

        return medicamentos
            .Where(m => m.Nombre.Contains(
                termino, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}