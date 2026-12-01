using Microsoft.EntityFrameworkCore;
using Vetcare.Domain.Entities;
using VetCare.Domain.Entities;

namespace VetCare.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Propietario> Propietarios { get; }
    DbSet<Mascota> Mascotas { get; }
    DbSet<ConsultaMedica> ConsultasMedicas { get; }
    DbSet<Medicamento> Medicamentos { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}