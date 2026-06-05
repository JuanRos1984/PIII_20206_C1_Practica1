using System;
using System.Collections.Generic;
using System.Text;

namespace FitLab.Ordenes
{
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
            Exitoso = exitoso;
            Mensaje = mensaje;
        }
    }
}
