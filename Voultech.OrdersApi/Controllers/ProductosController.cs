using Microsoft.AspNetCore.Mvc;
using Voultech.OrdersApi.Contracts;
using Voultech.OrdersApi.Services;

namespace Voultech.OrdersApi.Controllers;

[ApiController]
[Route("productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var p = await _service.CreateAsync(dto.Nombre, dto.Precio);
        return CreatedAtAction(nameof(GetAll), new { id = p.Id }, p);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var productos = await _service.GetAllAsync();
        return Ok(productos);
    }
}
