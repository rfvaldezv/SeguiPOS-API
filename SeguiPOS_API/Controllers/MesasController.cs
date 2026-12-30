using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/mesas")]
[Authorize]
public class MesasController : ControllerBase
{
    private readonly IMesaService _service;

    public MesasController(IMesaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? seccionId)
    {
        return Ok(await _service.GetAllAsync(seccionId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var mesa = await _service.GetByIdAsync(id);
        if (mesa == null) return NotFound();
        return Ok(mesa);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MesaCreateDto dto)
    {
        try
        {
            var mesa = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = mesa.Id }, mesa);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = new { codigo = "MES_001", mensaje = ex.Message } });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MesaUpdateDto dto)
    {
        var mesa = await _service.UpdateAsync(id, dto);
        if (mesa == null) return NotFound();
        return Ok(mesa);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}
