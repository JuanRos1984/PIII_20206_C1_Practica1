namespace FitLab.Ordenes;

public class ServicioNotificaciones
{
    public void EnviarConfirmacion(Orden orden, string contenidoFactura)
    {
        string asunto = $"Confirmación de orden #{orden.Id} - FITLAB";
        string cuerpo = $"Hola {orden.Cliente.Nombre}, Tu orden ha sido confirmada. " +
                        $"{contenidoFactura} Gracias por ser parte de FITLAB.";

        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: {asunto}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");

        string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] " +
                     $"Orden #{orden.Id} procesada. " +
                     $"Cliente: {orden.Cliente.Nombre}. " +
                     $"Total: RD${orden.Items.Sum(i => i.PrecioUnitario * i.Cantidad):N2}. " +
                     $"Factura: {orden.NumeroFactura}";
        Console.WriteLine(log);
    }

    public void EnviarCancelacion(Orden orden, string motivo)
    {
        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: Cancelación orden #{orden.Id} - FITLAB");
        Console.WriteLine($"[EMAIL] Tu orden #{orden.Id} fue cancelada. Motivo: {motivo}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");

        string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARNING] " +
                     $"Orden #{orden.Id} cancelada. " +
                     $"Cliente: {orden.Cliente.Nombre}. " +
                     $"Motivo: {motivo}";
        Console.WriteLine(log);
    }
}