namespace Voultech.OrdersApi.Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrdenId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; } = 1;

    public Orden? Orden { get; set; }
    public Product? Producto { get; set; }
}