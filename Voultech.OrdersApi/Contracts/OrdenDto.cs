using System.ComponentModel.DataAnnotations;

namespace Voultech.OrdersApi.Contracts;

public class OrdenDto
{
    public int Id { get; set; }
    public string Cliente { get; set; } = null!;
    public DateTime FechaCreacion { get; set; }
    public decimal Total { get; set; }

    public List<OrdenItemDto> Items { get; set; } = new();
}

public class OrdenItemDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public ProductoDto Producto { get; set; } = null!;
}

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public decimal Precio { get; set; }
}