namespace FitLab.Ordenes;

public class ServicioNotificaciones
{
    public void EnviarConfirmacion(Orden orden, string contenidoFactura)
    {
        string asunto = $"Confirmación de orden #{orden.Id} - FITLAB";
        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: {asunto}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");
    }

    public void EnviarCancelacion(Orden orden, string motivo)
    {
        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: Cancelación orden #{orden.Id} - FITLAB");
        Console.WriteLine($"[EMAIL] Tu orden #{orden.Id} fue cancelada. Motivo: {motivo}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");
    }
}