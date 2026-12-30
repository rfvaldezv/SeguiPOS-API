using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.Services;
using System.Security.Claims;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/menu")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly IMenuService _service;
    private readonly IUsuarioService _usuarioService;

    public MenuController(IMenuService service, IUsuarioService usuarioService)
    {
        _service = service;
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyMenu()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var usuario = await _usuarioService.GetByIdAsync(userId);
        if (usuario == null)
        {
            return NotFound();
        }

        var menu = await _service.GetMenuByNivelAsync(usuario.NivelId);
        return Ok(menu);
    }
}
