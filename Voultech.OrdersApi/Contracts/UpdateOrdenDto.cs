using System.ComponentModel.DataAnnotations;

namespace Voultech.OrdersApi.Contracts;

public class UpdateOrdenDto
{
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Cliente { get; set; } = null!;

        [Required]
        [MinLength(1)]
        public List<CreateOrdenItemDto> Items { get; set; } = new();
}
