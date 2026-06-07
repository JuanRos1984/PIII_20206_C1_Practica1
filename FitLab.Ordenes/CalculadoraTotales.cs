namespace FitLab.Ordenes;

public class CalculadoraTotales
{
    public decimal CalcularSubtotal(Orden orden)
    {
        decimal subtotal = 0;
        foreach (var item in orden.Items)
            subtotal += item.PrecioUnitario * item.Cantidad;
        return subtotal;
    }

    public decimal CalcularDescuento(decimal subtotal, TipoMembresia membresia)
    {
        if (membresia == TipoMembresia.Estandar)
            return subtotal * 0.05m;
        if (membresia == TipoMembresia.VIP)
            return subtotal * 0.15m;
        return 0;
    }

    public decimal CalcularItbis(decimal total) => total * 0.18m;
}