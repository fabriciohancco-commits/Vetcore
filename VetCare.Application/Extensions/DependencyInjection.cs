using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.Services;

namespace VetCare.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<PropietarioService>();
        services.AddScoped<MascotaService>();
        services.AddScoped<ConsultaMedicaService>();
        services.AddScoped<MedicamentoService>();

        return services;
    }
}