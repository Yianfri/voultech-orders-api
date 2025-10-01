using Voultech.OrdersApi.Domain.Entities;
using Voultech.OrdersApi.Contracts;

namespace Voultech.OrdersApi.Services;

public interface IOrdenService
{
    Task<Orden> CreateAsync(CreateOrdenDto dto);
    Task<List<Orden>> GetAllAsync(int page = 1, int pageSize = 50);
    Task<Orden?> GetByIdAsync(int id);
    Task<Orden?> UpdateAsync(int id, UpdateOrdenDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<OrdenDto>> GetPagedAsync(int skip, int take);
}
