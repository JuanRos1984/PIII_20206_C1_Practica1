namespace FitLab.Ordenes;

public class RepositorioOrdenes
{
    private static readonly List<Orden> _ordenes = new();

    public void Agregar(Orden orden)
    {
        orden.Id = _ordenes.Count + 1;
        _ordenes.Add(orden);
    }

    public Orden? BuscarPorId(int id)
    {
        return _ordenes.FirstOrDefault(o => o.Id == id);
    }

    public List<Orden> ObtenerTodas()
    {
        return new List<Orden>(_ordenes);
    }

    public static void Limpiar() => _ordenes.Clear();
}