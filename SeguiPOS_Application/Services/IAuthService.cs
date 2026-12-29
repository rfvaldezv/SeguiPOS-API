using SeguiPOS_Application.DTOs;

namespace SeguiPOS_Application.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(string pin);
    Task<UsuarioDto?> GetUsuarioAsync(int id);
}
