using Microsoft.AspNetCore.Mvc;
using Voultech.OrdersApi.Contracts;
using Voultech.OrdersApi.Services;

namespace Voultech.OrdersApi.Controllers;

[ApiController]
[Route("ordenes")]
public class OrdenesController : ControllerBase
{
    private readonly IOrdenService _service;

    public OrdenesController(IOrdenService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrdenDto dto)
    {
        var o = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = o.Id }, o);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) return BadRequest(new { message = "page debe ser >= 1" });
        if (pageSize < 1 || pageSize > 100) return BadRequest(new { message = "pageSize debe estar entre 1 y 100" });

        var skip = (page - 1) * pageSize;

        var orders = await _service.GetPagedAsync(skip, pageSize);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var o = await _service.GetByIdAsync(id);
        return o is null ? NotFound() : Ok(o);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrdenDto dto)
    {
        var o = await _service.UpdateAsync(id, dto);
        return o is null ? NotFound() : Ok(o);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
