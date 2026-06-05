using FitLab.Ordenes;

namespace FitLab.Ordenes;

public class OrdenServicio
{
    private readonly OrdenProcesador _procesador = new();
    private readonly FacturaFormatter _formatter = new();
    private static readonly OrdenRepository _repository = new();

    public ResultadoOrden ProcesarOrden(Orden orden)
    {
        if (orden == null)
            return new ResultadoOrden(false, "Orden nula.");

        if (orden.Cliente == null)
            return new ResultadoOrden(false, "Cliente requerido.");

        if (orden.Items == null || !orden.Items.Any())
            return new ResultadoOrden(false, "Orden sin ítems.");

        foreach (var item in orden.Items)
        {
            if (item.Cantidad <= 0)
                return new ResultadoOrden(false, $"Cantidad inválida en {item.Descripcion}");

            if (item.PrecioUnitario < 0)
                return new ResultadoOrden(false, $"Precio inválido en {item.Descripcion}");
        }

        // 🔥 AQUÍ ESTÁ EL CAMBIO IMPORTANTE
        var factura = _procesador.Procesar(orden);

        _repository.Guardar(orden);

        var contenidoFactura = _formatter.Formatear(factura, orden);

        return new ResultadoOrden(true, "Orden procesada exitosamente.")
        {
            OrdenId = orden.Id,
            NumeroFactura = factura.Numero,
            Subtotal = factura.Subtotal,
            Descuento = factura.Descuento,
            Itbis = factura.Itbis,
            Total = factura.Total,
            ContenidoFactura = contenidoFactura
        };
    }

    public ResultadoOrden CancelarOrden(int ordenId, string motivo)
    {
        var orden = _repository.Obtener(ordenId);

        if (orden == null)
            return new ResultadoOrden(false, $"No se encontró la orden #{ordenId}.");

        if (orden.Estado == EstadoOrden.Cancelada)
            return new ResultadoOrden(false, "La orden ya está cancelada.");

        orden.Estado = EstadoOrden.Cancelada;

        return new ResultadoOrden(true, "Orden cancelada exitosamente.")
        {
            OrdenId = ordenId
        };
    }

    public List<Orden> ObtenerTodasLasOrdenes()
        => _repository.ObtenerTodas();

    public static void LimpiarOrdenes()
        => _repository.Limpiar();
}