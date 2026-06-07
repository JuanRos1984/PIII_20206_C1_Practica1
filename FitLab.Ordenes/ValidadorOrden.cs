namespace FitLab.Ordenes;

public class ValidadorOrden
{
    public ResultadoOrden? Validar(Orden orden)
    {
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

        return null; // null significa que no hay errores
    }
}