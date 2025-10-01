using Microsoft.EntityFrameworkCore;
using Voultech.OrdersApi.Contracts;
using Voultech.OrdersApi.Domain.Entities;
using Voultech.OrdersApi.Infrastructure.Data;
using Voultech.OrdersApi.Domain.Exceptions;

namespace Voultech.OrdersApi.Services;

public class OrdenService : IOrdenService
{
    private readonly AppDbContext _db;
    private readonly IOrderPricingService _pricing;

    public OrdenService(AppDbContext db, IOrderPricingService pricing)
    {
        _db = db;
        _pricing = pricing;
    }

    public async Task<Orden> CreateAsync(CreateOrdenDto dto)
    {
        // Validar productos
        var productoIds = dto.Items.Select(i => i.ProductoId).Distinct().ToList();
        var productos = await _db.Productos.Where(p => productoIds.Contains(p.Id)).ToListAsync();
        if (productos.Count != productoIds.Count)
            throw new ArgumentException("Uno o más productos no existen.");

        var orden = new Orden { Cliente = dto.Cliente };
        foreach (var it in dto.Items)
        {
            orden.Items.Add(new OrderItem { ProductoId = it.ProductoId, Cantidad = it.Cantidad });
        }

        // Calcular total
        var itemsPrecio = orden.Items
            .Join(productos, i => i.ProductoId, p => p.Id, (i, p) => (p.Precio, i.Cantidad));
        orden.Total = _pricing.CalcularTotalConDescuentos(itemsPrecio);

        _db.Ordenes.Add(orden);
        await _db.SaveChangesAsync();
        return orden;
    }

    public async Task<List<Orden>> GetAllAsync(int page = 1, int pageSize = 50)
    {
        return await _db.Ordenes.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Producto)
            .OrderByDescending(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public Task<Orden?> GetByIdAsync(int id)
        => _db.Ordenes.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Producto)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Orden?> UpdateAsync(int id, UpdateOrdenDto dto)
    {
        var orden = await _db.Ordenes
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (orden is null) return null;

        // Validar productos
        var productoIds = dto.Items.Select(i => i.ProductoId).Distinct().ToList();
        var productos = await _db.Productos.Where(p => productoIds.Contains(p.Id)).ToListAsync();
        if (productos.Count != productoIds.Count)
            throw new BusinessException("Uno o más productos no existen."); //excepción definida en domain/exceptions

        orden.Cliente = dto.Cliente;

        // Reemplazar items
        _db.OrdenItems.RemoveRange(orden.Items);
        orden.Items.Clear();
        foreach (var it in dto.Items)
        {
            orden.Items.Add(new OrderItem { ProductoId = it.ProductoId, Cantidad = it.Cantidad });
        }

        var itemsPrecio = orden.Items
            .Join(productos, i => i.ProductoId, p => p.Id, (i, p) => (p.Precio, i.Cantidad));
        orden.Total = _pricing.CalcularTotalConDescuentos(itemsPrecio);

        await _db.SaveChangesAsync();
        return orden;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var orden = await _db.Ordenes.FindAsync(id);
        if (orden is null) return false;
        _db.Ordenes.Remove(orden);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<OrdenDto>> GetPagedAsync(int skip, int take)
    {
        return await _db.Ordenes
            .Include(o => o.Items)
            .ThenInclude(i => i.Producto)
            .OrderByDescending(o => o.Id)
            .Skip(skip)
            .Take(take)
            .Select(o => new OrdenDto
            {
                Id = o.Id,
                Cliente = o.Cliente,
                FechaCreacion = o.FechaCreacion,
                Total = o.Total,
                Items = o.Items.Select(i => new OrdenItemDto
                {
                    Id = i.Id,
                    ProductoId = i.ProductoId,
                    Cantidad = i.Cantidad,
                    Producto = new ProductoDto
                    {
                        Id = i.Producto!.Id,
                        Nombre = i.Producto!.Nombre,
                        Precio = i.Producto!.Precio
                    }
                }).ToList()
            })
            .ToListAsync();
    }

}
