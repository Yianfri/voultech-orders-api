namespace Voultech.OrdersApi.Domain.Entities;

public class Orden
{
    public int Id { get; set; }
    public required string Cliente { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}