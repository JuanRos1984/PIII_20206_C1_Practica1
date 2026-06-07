namespace FitLab.Ordenes;

public class OrdenServicio
{
    private readonly ValidadorOrden _validador = new();
    private readonly CalculadoraTotales _calculadora = new();
    private readonly GeneradorFacturas _generadorFacturas = new();
    private readonly RepositorioOrdenes _repositorio = new();
    private readonly ServicioNotificaciones _notificaciones = new();
    private readonly ServicioLog _log = new();

    public ResultadoOrden ProcesarOrden(Orden orden)
    {
        var error = _validador.Validar(orden);
        if (error != null) return error;

        decimal subtotal = _calculadora.CalcularSubtotal(orden);
        decimal descuento = _calculadora.CalcularDescuento(subtotal, orden.Cliente.Membresia);
        decimal total = subtotal - descuento;
        decimal itbis = _calculadora.CalcularItbis(total);
        decimal totalConItbis = total + itbis;

        orden.NumeroFactura = _generadorFacturas.GenerarNumero();
        orden.Estado = EstadoOrden.Confirmada;
        orden.Fecha = DateTime.Now;

        _repositorio.Agregar(orden);

        string contenidoFactura = _generadorFacturas.GenerarContenido(
            orden, subtotal, descuento, itbis, totalConItbis);

        _notificaciones.EnviarConfirmacion(orden, contenidoFactura);
        _log.LogOrdenProcesada(orden, totalConItbis, orden.NumeroFactura);

        return new ResultadoOrden(true, "Orden procesada exitosamente.")
        {
            OrdenId          = orden.Id,
            NumeroFactura    = orden.NumeroFactura,
            Subtotal         = subtotal,
            Descuento        = descuento,
            Itbis            = itbis,
            Total            = totalConItbis,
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
        _log.LogOrdenCancelada(orden, motivo);

        return new ResultadoOrden(true, "Orden cancelada exitosamente.")
        {
            OrdenId = ordenId
        };
    }

    public List<Orden> ObtenerTodasLasOrdenes() => _repositorio.ObtenerTodas();

    public static void LimpiarOrdenes() => RepositorioOrdenes.Limpiar();
}