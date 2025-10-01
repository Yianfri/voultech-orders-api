namespace Voultech.OrdersApi.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public decimal Precio { get; set; }
}