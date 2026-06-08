namespace FitLab.Ordenes;

public class OrdenServicio
{
    private readonly ValidadorOrden _validador;
    private readonly CalculadoraTotales _calculadora;
    private readonly AplicadorDescuentos _aplicadorDescuentos;
    private readonly GeneradorFactura _generadorFactura;
    private readonly RepositorioOrdenes _repositorio;
    private readonly ServicioNotificaciones _notificaciones;

    public OrdenServicio(
        ValidadorOrden validador,
        CalculadoraTotales calculadora,
        AplicadorDescuentos aplicadorDescuentos,
        GeneradorFactura generadorFactura,
        RepositorioOrdenes repositorio,
        ServicioNotificaciones notificaciones)
    {
        _validador = validador;
        _calculadora = calculadora;
        _aplicadorDescuentos = aplicadorDescuentos;
        _generadorFactura = generadorFactura;
        _repositorio = repositorio;
        _notificaciones = notificaciones;
    }

    public ResultadoOrden ProcesarOrden(Orden orden)
    {
        var error = _validador.Validar(orden);
        if (error != null) return error;

        decimal subtotal = _calculadora.CalcularSubtotal(orden);
        decimal descuento = _aplicadorDescuentos.CalcularDescuento(subtotal, orden.Cliente.Membresia);
        decimal total = subtotal - descuento;
        decimal itbis = total * 0.18m;
        decimal totalConItbis = total + itbis;

        orden.NumeroFactura = _generadorFactura.GenerarNumero();
        orden.Estado = EstadoOrden.Confirmada;
        orden.Fecha = DateTime.Now;

        _repositorio.Agregar(orden);

        string contenidoFactura = _generadorFactura.GenerarContenido(
            orden, subtotal, descuento, itbis, totalConItbis);

        _notificaciones.EnviarConfirmacion(orden, contenidoFactura);

        return new ResultadoOrden(true, "Orden procesada exitosamente.")
        {
            OrdenId = orden.Id,
            NumeroFactura = orden.NumeroFactura,
            Subtotal = subtotal,
            Descuento = descuento,
            Itbis = itbis,
            Total = totalConItbis,
            ContenidoFactura = contenidoFactura
        };
    }

    public ResultadoOrden CancelarOrden(int ordenId, string motivo)
    {
        var orden = _repositorio.BuscarPorId(ordenId);

        if (orden == null)
            return new ResultadoOrden(false, $"No se encontró la orden #{ordenId}.");

        if (orden.Estado == EstadoOrden.Cancelada)
            return new ResultadoOrden(false, "La orden ya está cancelada.");

        orden.Estado = EstadoOrden.Cancelada;

        _notificaciones.EnviarCancelacion(orden, motivo);

        return new ResultadoOrden(true, "Orden cancelada exitosamente.")
        {
            OrdenId = ordenId
        };
    }

    public List<Orden> ObtenerTodasLasOrdenes() => _repositorio.ObtenerTodas();

    public static void LimpiarOrdenes() => RepositorioOrdenes.Limpiar();
}