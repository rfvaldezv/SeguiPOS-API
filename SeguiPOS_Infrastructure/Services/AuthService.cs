using Microsoft.EntityFrameworkCore;
using SeguiPOS_Application.DTOs;
using SeguiPOS_Application.Services;
using SeguiPOS_Domain.Entities;
using SeguiPOS_Infrastructure.Data;

namespace SeguiPOS_Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly SeguiPOSContext _context;
    private readonly IJwtService _jwtService;

    public AuthService(SeguiPOSContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> LoginAsync(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
            return null;

        var usuarios = await _context.Usuarios
            .Include(u => u.Nivel)
            .Where(u => u.Activo)
            .ToListAsync();

        foreach (var usuario in usuarios)
        {
            if (BCrypt.Net.BCrypt.Verify(pin, usuario.PinHash))
            {
                var token = _jwtService.GenerateToken(usuario);
                return new LoginResponse
                {
                    Token = token,
                    UsuarioId = usuario.Id,
                    Nombre = usuario.Nombre,
                    Nivel = usuario.Nivel.Nombre,
                    Expiracion = DateTime.UtcNow.AddHours(8)
                };
            }
        }

        return null;
    }

    public async Task<UsuarioDto?> GetUsuarioAsync(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Nivel)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario == null) return null;

        return new UsuarioDto
        {
            Id = usuario.Id,
            Codigo = usuario.Codigo,
            Nombre = usuario.Nombre,
            Nivel = usuario.Nivel.Nombre
        };
    }
}
