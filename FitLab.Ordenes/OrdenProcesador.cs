using System;
using System.Linq;
using FitLab.Ordenes;

namespace FitLab.Ordenes;

public class OrdenProcesador
{
    private static int _contadorFacturas = 1000;

    public Factura Procesar(Orden orden)
    {
        Validar(orden);

        decimal subtotal = orden.Items.Sum(i => i.PrecioUnitario * i.Cantidad);
        decimal descuento = CalcularDescuento(subtotal, orden.Cliente.Membresia);
        decimal baseImponible = subtotal - descuento;
        decimal itbis = baseImponible * 0.18m;

        var factura = new Factura
        {
            Numero = $"FAC-{DateTime.Now:yyyyMMdd}-{++_contadorFacturas:D4}",
            Fecha = DateTime.Now,
            Subtotal = subtotal,
            Descuento = descuento,
            Itbis = itbis,
            Total = baseImponible + itbis
        };

        orden.Estado = EstadoOrden.Confirmada;
        orden.Fecha = factura.Fecha;

        return factura;
    }

    private void Validar(Orden orden)
    {
        if (orden == null)
            throw new Exception("Orden nula.");

        if (orden.Cliente == null)
            throw new Exception("Cliente requerido.");

        if (orden.Items == null || !orden.Items.Any())
            throw new Exception("Orden sin ítems.");

        foreach (var item in orden.Items)
        {
            if (item.Cantidad <= 0)
                throw new Exception($"Cantidad inválida en {item.Descripcion}");

            if (item.PrecioUnitario < 0)
                throw new Exception($"Precio inválido en {item.Descripcion}");
        }
    }

    private decimal CalcularDescuento(decimal subtotal, TipoMembresia membresia)
    {
        return membresia switch
        {
            TipoMembresia.Estandar => subtotal * 0.05m,
            TipoMembresia.VIP => subtotal * 0.15m,
            _ => 0m
        };
    }
}