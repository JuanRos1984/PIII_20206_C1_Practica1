using System;
using System.Collections.Generic;
using System.Text;

namespace FitLab.Ordenes
{
    public class Factura
    {
        public string Numero { get; init; }
        public DateTime Fecha { get; init; }

        public decimal Subtotal { get; init; }
        public decimal Descuento { get; init; }
        public decimal Itbis { get; init; }
        public decimal Total { get; init; }
    }
}
