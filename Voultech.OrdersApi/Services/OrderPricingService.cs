namespace Voultech.OrdersApi.Services;

public class OrderPricingService : IOrderPricingService
{
    public decimal CalcularTotalConDescuentos(IEnumerable<(decimal precio, int cantidad)> items)
    {
        decimal subtotal = items.Sum(x => x.precio * x.cantidad);

        // Descuento 10% si supera 500
        if (subtotal > 500m)
            subtotal *= 0.90m;

        // Descuento 5% adicional si tiene más de 5 productos distintos
        int distintos = items.Count();
        if (distintos > 5)
            subtotal *= 0.95m;

        return Math.Round(subtotal, 2, MidpointRounding.AwayFromZero);
    }
}
