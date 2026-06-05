using System;
using System.Collections.Generic;
using System.Text;

namespace FitLab.Ordenes
{
    public class FacturaFormatter
    {
        public string Formatear(Factura factura, Orden orden)
        {
            var sb = new StringBuilder();

            sb.AppendLine("════════════════════════════════");
            sb.AppendLine("        GIMNASIO FITLAB         ");
            sb.AppendLine("════════════════════════════════");
            sb.AppendLine($"Factura    : {factura.Numero}");
            sb.AppendLine($"Fecha      : {factura.Fecha:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Cliente    : {orden.Cliente.Nombre}");
            sb.AppendLine("────────────────────────────────");

            foreach (var item in orden.Items)
                sb.AppendLine($"{item.Descripcion,-20} x{item.Cantidad}");

            sb.AppendLine("────────────────────────────────");
            sb.AppendLine($"Subtotal   : RD${factura.Subtotal:N2}");
            sb.AppendLine($"Descuento  : RD${factura.Descuento:N2}");
            sb.AppendLine($"ITBIS      : RD${factura.Itbis:N2}");
            sb.AppendLine($"TOTAL      : RD${factura.Total:N2}");
            sb.AppendLine("════════════════════════════════");

            return sb.ToString();
        }
    }
}
