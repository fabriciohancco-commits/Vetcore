using Microsoft.EntityFrameworkCore;
using Vetcare.Domain.Entities;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Data;

public sealed class VetCareDbContext : DbContext
{
    public VetCareDbContext(DbContextOptions<VetCareDbContext> options)
        : base(options)
    {
    }

    public DbSet<Propietario> Propietarios => Set<Propietario>();

    public DbSet<Mascota> Mascotas => Set<Mascota>();

    public DbSet<ConsultaMedica> ConsultasMedicas => Set<ConsultaMedica>();

    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Propietario>()
            .ToTable("Propietarios");

        modelBuilder.Entity<Mascota>()
            .ToTable("Mascotas");

        modelBuilder.Entity<ConsultaMedica>()
            .ToTable("ConsultasMedicas");

        modelBuilder.Entity<Medicamento>()
            .ToTable("Medicamentos");

        modelBuilder.Entity<Mascota>()
            .HasOne<Propietario>()
            .WithMany()
            .HasForeignKey(m => m.PropietarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsultaMedica>()
            .HasOne(c => c.Mascota)
            .WithMany()
            .HasForeignKey(c => c.MascotaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}