using VetCare.Application.DTOs;

namespace VetCare.Application.Interfaces;

public interface IPropietarioService
{
    Task<List<PropietarioDto>> ObtenerTodosAsync();

    Task<PropietarioDto?> ObtenerPorIdAsync(int id);

    Task<PropietarioDto> CrearAsync(PropietarioDto propietario);

    Task<bool> ActualizarAsync(int id, PropietarioDto propietario);

    Task<bool> EliminarAsync(int id);
}