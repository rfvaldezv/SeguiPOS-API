namespace SeguiPOS_Application.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
    public DateTime Expiracion { get; set; }
}
