using RetoPedidos.Models;

namespace RetoPedidos.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> GetAllAsync();
    Task<Pedido?> GetByIdAsync(int id);
    Task<int> AddAsync(Pedido pedido);
    Task<bool> UpdateAsync(Pedido pedido);
    Task<bool> DeleteAsync(int id);
    Task<List<Pedido>> GetByClienteAsync(string cliente);
}
