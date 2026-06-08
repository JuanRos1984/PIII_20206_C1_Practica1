using System.Text;

namespace FitLab.Ordenes;

public class GeneradorFactura
{
    private static int _contador = 1000;

    public string GenerarNumero()
    {
        _contador++;
        return $"FAC-{DateTime.Now:yyyyMMdd}-{_contador:D4}";
    }

    public string GenerarContenido(Orden orden, decimal subtotal,
                                   decimal descuento, decimal itbis,
                                   decimal totalConItbis)
    {
        var sb = new StringBuilder();
        sb.AppendLine("════════════════════════════════");
        sb.AppendLine("        GIMNASIO FITLAB         ");
        sb.AppendLine("════════════════════════════════");
        sb.AppendLine($"Factura    : {orden.NumeroFactura}");
        sb.AppendLine($"Fecha      : {orden.Fecha:dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Cliente    : {orden.Cliente.Nombre}");
        sb.AppendLine($"Membresía  : {orden.Cliente.Membresia}");
        sb.AppendLine("────────────────────────────────");
        foreach (var item in orden.Items)
        {
            decimal lineTotal = item.PrecioUnitario * item.Cantidad;
            sb.AppendLine(
                $"{item.Descripcion,-20} x{item.Cantidad} = RD${lineTotal:N2}");
        }
        sb.AppendLine("────────────────────────────────");
        sb.AppendLine($"Subtotal   : RD${subtotal:N2}");
        if (descuento > 0)
            sb.AppendLine($"Descuento  : RD${descuento:N2}");
        sb.AppendLine($"ITBIS (18%): RD${itbis:N2}");
        sb.AppendLine($"TOTAL      : RD${totalConItbis:N2}");
        sb.AppendLine("════════════════════════════════");
        return sb.ToString();
    }
}