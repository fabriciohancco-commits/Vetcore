using Microsoft.AspNetCore.Mvc;
using VetCare.Application.Services;
using Vetcare.Domain.Entities;

namespace VetcareWebAPI.Controllers;

[ApiController]
[Route("api/medicamentos")]
public class MedicamentosController : ControllerBase
{
    private readonly MedicamentoService _service;

    public MedicamentosController(MedicamentoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var medicamento = await _service.ObtenerPorIdAsync(id);

        if (medicamento is null)
            return NotFound();

        return Ok(medicamento);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> BuscarPorNombre(string termino)
    {
        return Ok(await _service.BuscarPorNombreAsync(termino));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(Medicamento medicamento)
    {
        await _service.CrearAsync(medicamento);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = medicamento.Id },
            medicamento);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        Medicamento medicamento)
    {
        if (id != medicamento.Id)
            return BadRequest();

        var existente = await _service.ObtenerPorIdAsync(id);

        if (existente is null)
            return NotFound();

        await _service.ActualizarAsync(medicamento);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var medicamento = await _service.ObtenerPorIdAsync(id);

        if (medicamento is null)
            return NotFound();

        await _service.EliminarAsync(medicamento);;;

        return NoContent();
    }
}