using System.ComponentModel.DataAnnotations;

namespace Voultech.OrdersApi.Contracts;

public class CreateProductDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public int Precio { get; set; }
}