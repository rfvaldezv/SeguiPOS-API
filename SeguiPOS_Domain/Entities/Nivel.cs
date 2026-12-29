namespace SeguiPOS_Domain.Entities;

public class Nivel
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool VerCredito { get; set; } = false;
    public bool VerTarifas { get; set; } = false;
    public bool VerAlertas { get; set; } = false;
    public bool VerSusVentas { get; set; } = false;
    public bool Activo { get; set; } = true;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
