using FitLab.Ordenes;
using Xunit;

namespace FitLab.Ordenes.Tests;

/// <summary>
/// Tests del COMPORTAMIENTO EXTERNO de OrdenServicio.
/// Prueban QUÉ hace, no CÓMO está estructurado internamente.
/// Deben seguir pasando después del refactor.
/// </summary>
public class OrdenServicioTests : IDisposable
{
    private readonly OrdenServicio _servicio;

    public OrdenServicioTests()
    {
        OrdenServicio.LimpiarOrdenes();
        _servicio = new OrdenServicio(
            new ValidadorOrden(),
            new CalculadoraTotales(),
            new AplicadorDescuentos(),
            new GeneradorFactura(),
            new RepositorioOrdenes(),
            new ServicioNotificaciones()
        );
    }

    public void Dispose() => OrdenServicio.LimpiarOrdenes();

    // ── helpers ────────────────────────────────────────────

    private static Cliente ClienteBasico() => new()
    {
        Id        = 1,
        Nombre    = "Ana Pérez",
        Email     = "ana@fitlab.com",
        Cedula    = "001-0000001-1",
        Membresia = TipoMembresia.Basica
    };

    private static Cliente ClienteVIP() => new()
    {
        Id        = 2,
        Nombre    = "Luis García",
        Email     = "luis@fitlab.com",
        Cedula    = "001-0000002-2",
        Membresia = TipoMembresia.VIP
    };

    private static Orden OrdenConItems(Cliente cliente) => new()
    {
        Cliente = cliente,
        Items   = new List<ItemOrden>
        {
            new() { Descripcion = "Plan mensual",    PrecioUnitario = 1500m, Cantidad = 1 },
            new() { Descripcion = "Clases de yoga",  PrecioUnitario = 800m,  Cantidad = 2 }
        }
    };

    // ── PROCESAMIENTO EXITOSO ──────────────────────────────

    [Fact]
    public void ProcesarOrden_OrdenValida_RetornaExitoso()
    {
        var orden = OrdenConItems(ClienteBasico());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.True(resultado.Exitoso);
    }

    [Fact]
    public void ProcesarOrden_OrdenValida_AsignaId()
    {
        var orden = OrdenConItems(ClienteBasico());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.True(resultado.OrdenId > 0);
    }

    [Fact]
    public void ProcesarOrden_OrdenValida_GeneraNumeroFactura()
    {
        var orden = OrdenConItems(ClienteBasico());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.False(string.IsNullOrEmpty(resultado.NumeroFactura));
        Assert.StartsWith("FAC-", resultado.NumeroFactura);
    }

    [Fact]
    public void ProcesarOrden_OrdenValida_CalculaSubtotalCorrecto()
    {
        var orden = OrdenConItems(ClienteBasico());
        // 1500 * 1 + 800 * 2 = 3100
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(3100m, resultado.Subtotal);
    }

    [Fact]
    public void ProcesarOrden_ClienteBasico_SinDescuento()
    {
        var orden = OrdenConItems(ClienteBasico());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(0m, resultado.Descuento);
    }

    [Fact]
    public void ProcesarOrden_ClienteEstandar_Descuento5Porciento()
    {
        var cliente = new Cliente
        {
            Id = 3, Nombre = "Carlos", Email = "c@fitlab.com",
            Cedula = "001-0000003-3", Membresia = TipoMembresia.Estandar
        };
        var orden = OrdenConItems(cliente);
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(3100m * 0.05m, resultado.Descuento);
    }

    [Fact]
    public void ProcesarOrden_ClienteVIP_Descuento15Porciento()
    {
        var orden = OrdenConItems(ClienteVIP());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(3100m * 0.15m, resultado.Descuento);
    }

    [Fact]
    public void ProcesarOrden_CalculaItbis18Porciento()
    {
        var orden = OrdenConItems(ClienteBasico());
        // Subtotal 3100, sin descuento → ITBIS = 3100 * 0.18 = 558
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(3100m * 0.18m, resultado.Itbis);
    }

    [Fact]
    public void ProcesarOrden_CalculaTotalCorrecto()
    {
        var orden = OrdenConItems(ClienteVIP());
        // Subtotal=3100, descuento=465, base=2635, itbis=474.3, total=3109.3
        decimal subtotal    = 3100m;
        decimal descuento   = subtotal * 0.15m;
        decimal base_       = subtotal - descuento;
        decimal itbis       = base_ * 0.18m;
        decimal totalEsp    = base_ + itbis;

        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Equal(totalEsp, resultado.Total);
    }

    [Fact]
    public void ProcesarOrden_ContenidoFacturaMencionaNombreCliente()
    {
        var orden = OrdenConItems(ClienteBasico());
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.Contains("Ana Pérez", resultado.ContenidoFactura);
    }

    [Fact]
    public void ProcesarOrden_OrdenQuedaEnEstadoConfirmada()
    {
        var orden = OrdenConItems(ClienteBasico());
        _servicio.ProcesarOrden(orden);
        Assert.Equal(EstadoOrden.Confirmada, orden.Estado);
    }

    [Fact]
    public void ProcesarOrden_OrdenQuedarRegistrada()
    {
        var orden = OrdenConItems(ClienteBasico());
        _servicio.ProcesarOrden(orden);
        var todas = _servicio.ObtenerTodasLasOrdenes();
        Assert.Single(todas);
    }

    // ── VALIDACIONES ───────────────────────────────────────

    [Fact]
    public void ProcesarOrden_OrdenNula_RetornaFallo()
    {
        var resultado = _servicio.ProcesarOrden(null!);
        Assert.False(resultado.Exitoso);
    }

    [Fact]
    public void ProcesarOrden_SinCliente_RetornaFallo()
    {
        var orden = new Orden { Items = new List<ItemOrden>
            { new() { Descripcion = "Test", PrecioUnitario = 100m, Cantidad = 1 } } };
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.False(resultado.Exitoso);
    }

    [Fact]
    public void ProcesarOrden_SinItems_RetornaFallo()
    {
        var orden = new Orden { Cliente = ClienteBasico(), Items = new List<ItemOrden>() };
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.False(resultado.Exitoso);
    }

    [Fact]
    public void ProcesarOrden_ItemConCantidadCero_RetornaFallo()
    {
        var orden = new Orden
        {
            Cliente = ClienteBasico(),
            Items = new List<ItemOrden>
                { new() { Descripcion = "Plan", PrecioUnitario = 1500m, Cantidad = 0 } }
        };
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.False(resultado.Exitoso);
    }

    [Fact]
    public void ProcesarOrden_ItemConPrecioNegativo_RetornaFallo()
    {
        var orden = new Orden
        {
            Cliente = ClienteBasico(),
            Items = new List<ItemOrden>
                { new() { Descripcion = "Plan", PrecioUnitario = -100m, Cantidad = 1 } }
        };
        var resultado = _servicio.ProcesarOrden(orden);
        Assert.False(resultado.Exitoso);
    }

    // ── CANCELACIÓN ────────────────────────────────────────

    [Fact]
    public void CancelarOrden_OrdenExistente_RetornaExitoso()
    {
        var orden = OrdenConItems(ClienteBasico());
        var procesado = _servicio.ProcesarOrden(orden);
        var cancelado = _servicio.CancelarOrden(procesado.OrdenId, "Solicitud del cliente");
        Assert.True(cancelado.Exitoso);
    }

    [Fact]
    public void CancelarOrden_OrdenExistente_QuedaEnEstadoCancelada()
    {
        var orden = OrdenConItems(ClienteBasico());
        var procesado = _servicio.ProcesarOrden(orden);
        _servicio.CancelarOrden(procesado.OrdenId, "Solicitud del cliente");
        Assert.Equal(EstadoOrden.Cancelada, orden.Estado);
    }

    [Fact]
    public void CancelarOrden_OrdenInexistente_RetornaFallo()
    {
        var resultado = _servicio.CancelarOrden(999, "No existe");
        Assert.False(resultado.Exitoso);
    }

    [Fact]
    public void CancelarOrden_OrdenYaCancelada_RetornaFallo()
    {
        var orden = OrdenConItems(ClienteBasico());
        var procesado = _servicio.ProcesarOrden(orden);
        _servicio.CancelarOrden(procesado.OrdenId, "Primera cancelación");
        var segundaCancelacion = _servicio.CancelarOrden(procesado.OrdenId, "Segunda cancelación");
        Assert.False(segundaCancelacion.Exitoso);
    }
}
