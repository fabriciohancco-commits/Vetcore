using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;

namespace VetCare.Application.Services;

public sealed class ConsultaMedicaService
{
    private readonly IRepository<ConsultaMedica> _repository;

    public ConsultaMedicaService(IRepository<ConsultaMedica> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ConsultaMedica>> ObtenerTodasAsync(
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<ConsultaMedica?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CrearAsync(
        ConsultaMedica consulta,
        CancellationToken cancellationToken = default)
    {
        await _repository.AddAsync(consulta, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarAsync(
        ConsultaMedica consulta,
        CancellationToken cancellationToken = default)
    {
        _repository.Update(consulta);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(
        ConsultaMedica consulta,
        CancellationToken cancellationToken = default)
    {
        _repository.Delete(consulta);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ConsultaMedica>> BuscarPorMascotaAsync(
        int mascotaId,
        CancellationToken cancellationToken = default)
    {
        var consultas = await _repository.GetAllAsync(cancellationToken);

        return consultas
            .Where(c => c.MascotaId == mascotaId)
            .OrderByDescending(c => c.FechaConsulta)
            .ToList();
    }
}