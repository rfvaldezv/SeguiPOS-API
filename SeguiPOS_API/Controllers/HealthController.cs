using Microsoft.AspNetCore.Mvc;

namespace SeguiPOS_API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            servicio = "SeguiPOS API",
            version = "1.0.0",
            fecha = DateTime.UtcNow
        });
    }
}
