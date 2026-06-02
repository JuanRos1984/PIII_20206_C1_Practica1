using System.Text;

namespace FitLab.Ordenes;

/// <summary>
/// Servicio que procesa órdenes del gimnasio FITLAB.
/// </summary>
public class OrdenServicio
{
    // Simula una base de datos en memoria
    private static readonly List<Orden> _ordenes = new();
    private static int _contadorFacturas = 1000;

    /// <summary>
    /// Procesa una orden completa: valida, calcula, persiste,
    /// notifica al cliente y genera la factura.
    /// </summary>
    public ResultadoOrden ProcesarOrden(Orden orden)
    {
        // ── RESPONSABILIDAD 1: Validar la orden ────────────
        if (orden == null)
            return new ResultadoOrden(false, "La orden no puede ser nula.");

        if (orden.Cliente == null)
            return new ResultadoOrden(false, "La orden debe tener un cliente.");

        if (orden.Items == null || orden.Items.Count == 0)
            return new ResultadoOrden(false, "La orden debe tener al menos un ítem.");

        foreach (var item in orden.Items)
        {
            if (item.Cantidad <= 0)
                return new ResultadoOrden(false,
                    $"El ítem '{item.Descripcion}' tiene cantidad inválida.");

            if (item.PrecioUnitario < 0)
                return new ResultadoOrden(false,
                    $"El ítem '{item.Descripcion}' tiene precio inválido.");
        }

        // ── RESPONSABILIDAD 2: Calcular subtotal ───────────
        decimal subtotal = 0;
        foreach (var item in orden.Items)
            subtotal += item.PrecioUnitario * item.Cantidad;

        // ── RESPONSABILIDAD 3: Aplicar descuento ──────────
        decimal descuento = 0;
        if (orden.Cliente.Membresia == TipoMembresia.Estandar)
            descuento = subtotal * 0.05m;
        else if (orden.Cliente.Membresia == TipoMembresia.VIP)
            descuento = subtotal * 0.15m;

        decimal total = subtotal - descuento;
        decimal itbis = total * 0.18m;
        decimal totalConItbis = total + itbis;

        // ── RESPONSABILIDAD 4: Generar número de factura ───
        _contadorFacturas++;
        string numeroFactura = $"FAC-{DateTime.Now:yyyyMMdd}-{_contadorFacturas:D4}";
        orden.NumeroFactura = numeroFactura;
        orden.Estado = EstadoOrden.Confirmada;
        orden.Fecha = DateTime.Now;

        // ── RESPONSABILIDAD 5: Persistir la orden ─────────
        orden.Id = _ordenes.Count + 1;
        _ordenes.Add(orden);

        // ── RESPONSABILIDAD 6: Generar contenido factura ───
        var sbFactura = new StringBuilder();
        sbFactura.AppendLine("════════════════════════════════");
        sbFactura.AppendLine("        GIMNASIO FITLAB         ");
        sbFactura.AppendLine("════════════════════════════════");
        sbFactura.AppendLine($"Factura    : {numeroFactura}");
        sbFactura.AppendLine($"Fecha      : {orden.Fecha:dd/MM/yyyy HH:mm}");
        sbFactura.AppendLine($"Cliente    : {orden.Cliente.Nombre}");
        sbFactura.AppendLine($"Membresía  : {orden.Cliente.Membresia}");
        sbFactura.AppendLine("────────────────────────────────");
        foreach (var item in orden.Items)
        {
            decimal lineTotal = item.PrecioUnitario * item.Cantidad;
            sbFactura.AppendLine(
                $"{item.Descripcion,-20} x{item.Cantidad} = RD${lineTotal:N2}");
        }
        sbFactura.AppendLine("────────────────────────────────");
        sbFactura.AppendLine($"Subtotal   : RD${subtotal:N2}");
        if (descuento > 0)
            sbFactura.AppendLine($"Descuento  : RD${descuento:N2}");
        sbFactura.AppendLine($"ITBIS (18%): RD${itbis:N2}");
        sbFactura.AppendLine($"TOTAL      : RD${totalConItbis:N2}");
        sbFactura.AppendLine("════════════════════════════════");

        string contenidoFactura = sbFactura.ToString();

        // ── RESPONSABILIDAD 7: Enviar email ────────────────
        // (simulado — en producción usaría SmtpClient o SendGrid)
        string asunto = $"Confirmación de orden #{orden.Id} - FITLAB";
        string cuerpo = $"Hola {orden.Cliente.Nombre},

" +
                        $"Tu orden ha sido confirmada.

" +
                        $"{contenidoFactura}

" +
                        "Gracias por ser parte de FITLAB.";

        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: {asunto}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");

        // ── RESPONSABILIDAD 8: Escribir log ────────────────
        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] " +
                          $"Orden #{orden.Id} procesada. " +
                          $"Cliente: {orden.Cliente.Nombre}. " +
                          $"Total: RD${totalConItbis:N2}. " +
                          $"Factura: {numeroFactura}";
        Console.WriteLine(logEntry);

        return new ResultadoOrden(true, "Orden procesada exitosamente.")
        {
            OrdenId         = orden.Id,
            NumeroFactura   = numeroFactura,
            Subtotal        = subtotal,
            Descuento       = descuento,
            Itbis           = itbis,
            Total           = totalConItbis,
            ContenidoFactura = contenidoFactura
        };
    }

    /// <summary>
    /// Cancela una orden existente por su ID.
    /// </summary>
    public ResultadoOrden CancelarOrden(int ordenId, string motivo)
    {
        // ── RESPONSABILIDAD 1: Buscar la orden ─────────────
        var orden = _ordenes.FirstOrDefault(o => o.Id == ordenId);

        if (orden == null)
            return new ResultadoOrden(false, $"No se encontró la orden #{ordenId}.");

        if (orden.Estado == EstadoOrden.Cancelada)
            return new ResultadoOrden(false, "La orden ya está cancelada.");

        // ── RESPONSABILIDAD 2: Cambiar estado ──────────────
        orden.Estado = EstadoOrden.Cancelada;

        // ── RESPONSABILIDAD 3: Notificar al cliente ────────
        Console.WriteLine($"[EMAIL] Para: {orden.Cliente.Email}");
        Console.WriteLine($"[EMAIL] Asunto: Cancelación orden #{ordenId} - FITLAB");
        Console.WriteLine($"[EMAIL] Tu orden #{ordenId} fue cancelada. Motivo: {motivo}");
        Console.WriteLine($"[EMAIL] Enviado correctamente.");

        // ── RESPONSABILIDAD 4: Log ─────────────────────────
        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARNING] " +
                          $"Orden #{ordenId} cancelada. " +
                          $"Cliente: {orden.Cliente.Nombre}. " +
                          $"Motivo: {motivo}";
        Console.WriteLine(logEntry);

        return new ResultadoOrden(true, "Orden cancelada exitosamente.")
        {
            OrdenId = ordenId
        };
    }

    /// <summary>
    /// Retorna todas las órdenes registradas.
    /// </summary>
    public List<Orden> ObtenerTodasLasOrdenes() => new List<Orden>(_ordenes);

    /// <summary>
    /// Limpia las órdenes (útil para tests).
    /// </summary>
    public static void LimpiarOrdenes() => _ordenes.Clear();
}

public class ResultadoOrden
{
    public bool Exitoso { get; }
    public string Mensaje { get; }
    public int OrdenId { get; set; }
    public string? NumeroFactura { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Itbis { get; set; }
    public decimal Total { get; set; }
    public string? ContenidoFactura { get; set; }

    public ResultadoOrden(bool exitoso, string mensaje)
    {
        Exitoso  = exitoso;
        Mensaje  = mensaje;
    }
}
