using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Common.Interfaces;

public interface IPedidoRepository
{
    Task<int> CreateAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> GetByUserIdAsync(int idUsuario);
}
