namespace FitLab.Ordenes;

public class Orden
{
    public int Id { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public List<ItemOrden> Items { get; set; } = new();
    public DateTime Fecha { get; set; }
    public EstadoOrden Estado { get; set; }
    public string? NumeroFactura { get; set; }
}

public enum EstadoOrden
{
    Pendiente,
    Confirmada,
    Cancelada
}
