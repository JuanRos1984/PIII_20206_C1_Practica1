namespace FitLab.Ordenes;

public class AplicadorDescuentos
{
    public decimal CalcularDescuento(decimal subtotal, TipoMembresia membresia)
    {
        if (membresia == TipoMembresia.Estandar)
            return subtotal * 0.05m;

        if (membresia == TipoMembresia.VIP)
            return subtotal * 0.15m;

        return 0;
    }
}