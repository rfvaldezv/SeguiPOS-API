using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/niveles")]
[Authorize]
public class NivelesController : ControllerBase
{
    private readonly INivelService _service;

    public NivelesController(INivelService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var nivel = await _service.GetByIdAsync(id);
        if (nivel == null) return NotFound();
        return Ok(nivel);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NivelCreateDto dto)
    {
        try
        {
            var nivel = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = nivel.Id }, nivel);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = new { codigo = "NIV_001", mensaje = ex.Message } });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] NivelUpdateDto dto)
    {
        var nivel = await _service.UpdateAsync(id, dto);
        if (nivel == null) return NotFound();
        return Ok(nivel);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = new { codigo = "NIV_002", mensaje = ex.Message } });
        }
    }
}
