namespace SeguiPOS_Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string PinHash { get; set; } = string.Empty;
    public int NivelId { get; set; }
    public bool Activo { get; set; } = true;
    public bool PermiteAbrirCajon { get; set; } = false;
    public string? CveXref { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public string? UsuarioCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }

    public Nivel Nivel { get; set; } = null!;
}
