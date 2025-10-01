using Microsoft.EntityFrameworkCore;
using Voultech.OrdersApi.Domain.Entities;
using Voultech.OrdersApi.Infrastructure.Data;

namespace Voultech.OrdersApi.Services;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _db;

    public ProductoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Product> CreateAsync(string nombre, decimal precio)
    {
        var p = new Product { Nombre = nombre, Precio = precio };
        _db.Productos.Add(p);
        await _db.SaveChangesAsync();
        return p;
    }

    public Task<List<Product>> GetAllAsync()
        => _db.Productos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public Task<Product?> GetByIdAsync(int id)
        => _db.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
}
