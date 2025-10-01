using Voultech.OrdersApi.Domain.Entities;

namespace Voultech.OrdersApi.Services;

public interface IProductoService
{
    Task<Product> CreateAsync(string nombre, decimal precio);
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
}
