namespace FitLab.Ordenes;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public TipoMembresia Membresia { get; set; }
}

public enum TipoMembresia
{
    Basica,
    Estandar,
    VIP
}
