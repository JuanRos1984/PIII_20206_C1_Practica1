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
}