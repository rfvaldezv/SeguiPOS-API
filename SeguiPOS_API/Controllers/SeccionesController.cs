using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/secciones")]
[Authorize]
public class SeccionesController : ControllerBase
{
    private readonly ISeccionService _service;

    public SeccionesController(ISeccionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var seccion = await _service.GetByIdAsync(id);
        if (seccion == null) return NotFound();
        return Ok(seccion);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SeccionCreateDto dto)
    {
        try
        {
            var seccion = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = seccion.Id }, seccion);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = new { codigo = "SEC_001", mensaje = ex.Message } });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] SeccionUpdateDto dto)
    {
        var seccion = await _service.UpdateAsync(id, dto);
        if (seccion == null) return NotFound();
        return Ok(seccion);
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
            return BadRequest(new { error = new { codigo = "SEC_002", mensaje = ex.Message } });
        }
    }
}
