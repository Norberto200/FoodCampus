using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Application.DTOs;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Services;

public class PedidoService(IPedidoRepository repository)
{
    public async Task<int> CrearPedidoAsync(CrearPedidoRequest request)
    {
        // La validación de negocio (CostoEnvio >= 0, etc) ocurre dentro de la entidad Pedido
        var pedido = new Pedido
        {
            IdUsuario = request.IdUsuario,
            CostoEnvio = request.CostoEnvio,
            FechaHora = DateTime.Now
        };

        foreach (var item in request.Detalles)
        {
            pedido.Detalles.Add(new DetallePedido
            {
                IdPlatillo = item.IdPlatillo,
                Cantidad = item.Cantidad,
                Subtotal = item.Cantidad * item.PrecioUnitario
            });
        }

        return await repository.CreateAsync(pedido);
    }

    public async Task<IEnumerable<Pedido>> ConsultarPedidosPorUsuarioAsync(int idUsuario)
    {
        return await repository.GetByUserIdAsync(idUsuario);
    }
}
