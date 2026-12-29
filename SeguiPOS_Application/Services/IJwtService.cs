using SeguiPOS_Domain.Entities;

namespace SeguiPOS_Application.Services;

public interface IJwtService
{
    string GenerateToken(Usuario usuario);
}
