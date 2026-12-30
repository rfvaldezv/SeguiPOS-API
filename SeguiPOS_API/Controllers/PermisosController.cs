using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/permisos")]
[Authorize]
public class PermisosController : ControllerBase
{
    private readonly IPermisoService _service;

    public PermisosController(IPermisoService service)
    {
        _service = service;
    }

    [HttpGet("nivel/{nivelId}")]
    public async Task<IActionResult> GetByNivel(int nivelId)
    {
        return Ok(await _service.GetByNivelAsync(nivelId));
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate([FromBody] PermisoCreateDto dto)
    {
        return Ok(await _service.CreateOrUpdateAsync(dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}
