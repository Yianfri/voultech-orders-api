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
            (100, 1),
            (200, 2)
        };

        var total = service.CalcularTotalConDescuentos(items);

        Assert.Equal(500, total); // 100*1 + 200*2 = 500
    }
}
