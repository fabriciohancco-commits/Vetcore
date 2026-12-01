using Microsoft.AspNetCore.Mvc;
using VetCare.Application.Services;
using VetCare.Domain.Entities;

namespace VetcareWebAPI.Controllers;

[ApiController]
[Route("api/consultas")]
public class ConsultasController : ControllerBase
{
    private readonly ConsultaMedicaService _service;

    public ConsultasController(ConsultaMedicaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas()
    {
        return Ok(await _service.ObtenerTodasAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var consulta = await _service.ObtenerPorIdAsync(id);

        if (consulta is null)
            return NotFound();

        return Ok(consulta);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> BuscarPorMascota(int mascotaId)
    {
        return Ok(await _service.BuscarPorMascotaAsync(mascotaId));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ConsultaMedica consulta)
    {
        await _service.CrearAsync(consulta);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = consulta.Id },
            consulta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        ConsultaMedica consulta)
    {
        if (id != consulta.Id)
            return BadRequest();

        var existente = await _service.ObtenerPorIdAsync(id);

        if (existente is null)
            return NotFound();

        await _service.ActualizarAsync(consulta);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var consulta = await _service.ObtenerPorIdAsync(id);

        if (consulta is null)
            return NotFound();

        await _service.EliminarAsync(consulta);;

        return NoContent();
    }
}