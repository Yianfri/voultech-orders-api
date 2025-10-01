using System.ComponentModel.DataAnnotations;

namespace Voultech.OrdersApi.Contracts;

public class CreateOrdenDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Cliente { get; set; } = null!;

    [Required]
    [MinLength(1, ErrorMessage = "La orden debe contener al menos un item")]
    public List<CreateOrdenItemDto> Items { get; set; } = new();
}

public class CreateOrdenItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }
}
