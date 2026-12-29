using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;
using System.Security.Claims;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var resultado = await _authService.LoginAsync(request.Pin);
        if (resultado == null)
        {
            return Unauthorized(new
            {
                error = new
                {
                    codigo = "AUTH_001",
                    mensaje = "PIN incorrecto"
                }
            });
        }

        return Ok(resultado);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new
            {
                error = new
                {
                    codigo = "AUTH_002",
                    mensaje = "Token inválido"
                }
            });
        }

        var usuario = await _authService.GetUsuarioAsync(userId);
        if (usuario == null)
        {
            return NotFound(new
            {
                error = new
                {
                    codigo = "AUTH_003",
                    mensaje = "Usuario no encontrado"
                }
            });
        }

        return Ok(usuario);
    }
}
