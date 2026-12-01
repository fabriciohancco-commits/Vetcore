using Microsoft.AspNetCore.Mvc;
using VetCare.Application.Services;
using VetCare.Domain.Entities;

namespace VetcareWebAPI.Controllers;

[ApiController]
[Route("api/mascotas")]
public sealed class MascotasController : ControllerBase
{
    private readonly MascotaService _service;

    public MascotasController(MascotaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas(CancellationToken ct)
    {
        return Ok(await _service.ObtenerTodasAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
    {
        var mascota = await _service.ObtenerPorIdAsync(id, ct);

        return mascota is null ? NotFound() : Ok(mascota);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string especie,
        CancellationToken ct)
    {
        return Ok(await _service.BuscarPorEspecieAsync(especie, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        Mascota mascota,
        CancellationToken ct)
    {
        await _service.CrearAsync(mascota, ct);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = mascota.Id },
            mascota);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        Mascota mascota,
        CancellationToken ct)
    {
        if (id != mascota.Id)
            return BadRequest("El ID no coincide.");

        var existente = await _service.ObtenerPorIdAsync(id, ct);

        if (existente is null)
            return NotFound();

        await _service.ActualizarAsync(mascota, ct);

        return Ok(mascota);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        var mascota = await _service.ObtenerPorIdAsync(id, ct);

        if (mascota is null)
            return NotFound();

        await _service.EliminarAsync(mascota, ct);

        return NoContent();
    }
}
