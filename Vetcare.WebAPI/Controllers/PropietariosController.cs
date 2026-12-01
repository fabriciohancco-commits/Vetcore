using Microsoft.AspNetCore.Mvc;
using VetCare.Application.Services;
using VetCare.Domain.Entities;

namespace VetcareWebAPI.Controllers;

[ApiController]
[Route("api/propietarios")]
public sealed class PropietariosController : ControllerBase
{
    private readonly PropietarioService _service;

    public PropietariosController(PropietarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos(CancellationToken ct)
    {
        return Ok(await _service.ObtenerTodosAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken ct)
    {
        var propietario = await _service.ObtenerPorIdAsync(id, ct);

        return propietario is null ? NotFound() : Ok(propietario);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] string termino,
        CancellationToken ct)
    {
        return Ok(await _service.BuscarAsync(termino, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        Propietario propietario,
        CancellationToken ct)
    {
        await _service.CrearAsync(propietario, ct);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = propietario.Id },
            propietario);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        Propietario propietario,
        CancellationToken ct)
    {
        if (id != propietario.Id)
            return BadRequest("El ID no coincide.");

        var existente = await _service.ObtenerPorIdAsync(id, ct);

        if (existente is null)
            return NotFound();

        await _service.ActualizarAsync(propietario, ct);

        return Ok(propietario);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        var propietario = await _service.ObtenerPorIdAsync(id, ct);

        if (propietario is null)
            return NotFound();

        await _service.EliminarAsync(propietario, ct);

        return NoContent();
    }
}
