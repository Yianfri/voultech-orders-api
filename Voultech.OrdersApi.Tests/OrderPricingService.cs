using Voultech.OrdersApi.Services;
using Xunit;

public class OrderPricingServiceTests
{
    [Fact]
    public void CalcularTotalConDescuentos_SinDescuento()
    {
        var service = new OrderPricingService();
        var items = new List<(decimal precio, int cantidad)>
        {
            (100, 1),  // 100
            (200, 2)   // 400
        };

        var total = service.CalcularTotalConDescuentos(items);

        Assert.Equal(500, total); // subtotal = 500 -> sin descuentos
    }

    [Fact]
    public void CalcularTotalConDescuentos_Descuento10Porciento()
    {
        var service = new OrderPricingService();
        var items = new List<(decimal precio, int cantidad)>
        {
            (600, 1)  // subtotal = 600
        };

        var total = service.CalcularTotalConDescuentos(items);

        Assert.Equal(540, total); // 600 - 10% = 540
    }

    [Fact]
    public void CalcularTotalConDescuentos_Descuento5Porciento()
    {
        var service = new OrderPricingService();
        var items = new List<(decimal precio, int cantidad)>
        {
            (50, 1),
            (60, 1),
            (70, 1),
            (80, 1),
            (90, 1),
            (100, 1)  // 6 productos distintos -> subtotal = 450
        };

        var total = service.CalcularTotalConDescuentos(items);

        Assert.Equal(427.5m, total); // 450 - 5% = 427.5
    }

    [Fact]
    public void CalcularTotalConDescuentos_AmbosDescuentos()
    {
        var service = new OrderPricingService();
        var items = new List<(decimal precio, int cantidad)>
        {
            (200, 1),
            (150, 1),
            (180, 1),
            (220, 1),
            (100, 1),
            (120, 1)  // subtotal = 970
        };

        var total = service.CalcularTotalConDescuentos(items);

        Assert.Equal(829.35m, total); 
        // 970 - 10% = 873 → 873 - 5% = 829.35
    }
}
