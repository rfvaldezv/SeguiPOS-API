namespace SeguiPOS_Application.DTOs;

public class UsuarioDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty;
}
