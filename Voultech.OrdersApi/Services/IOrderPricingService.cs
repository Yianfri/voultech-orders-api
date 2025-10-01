namespace Voultech.OrdersApi.Services;

public interface IOrderPricingService
{
    decimal CalcularTotalConDescuentos(IEnumerable<(decimal precio, int cantidad)> items);
}