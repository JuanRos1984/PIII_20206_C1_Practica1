namespace FitLab.Ordenes;

public class ServicioLog
{
    public void LogOrdenProcesada(Orden orden, decimal total, string numeroFactura)
    {
        string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] " +
                     $"Orden #{orden.Id} procesada. " +
                     $"Cliente: {orden.Cliente.Nombre}. " +
                     $"Total: RD${total:N2}. " +
                     $"Factura: {numeroFactura}";
        Console.WriteLine(log);
    }

    public void LogOrdenCancelada(Orden orden, string motivo)
    {
        string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARNING] " +
                     $"Orden #{orden.Id} cancelada. " +
                     $"Cliente: {orden.Cliente.Nombre}. " +
                     $"Motivo: {motivo}";
        Console.WriteLine(log);
    }
}