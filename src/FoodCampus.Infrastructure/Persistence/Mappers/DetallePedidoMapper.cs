using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Models;

namespace FoodCampus.Infrastructure.Persistence.Mappers;

public static class DetallePedidoMapper
{
    public static DetallePedido ToDomain(this DetallePedidoModel model) => new()
    {
        IdDetalle = model.IdDetalle,
        IdPedido = model.IdPedido,
        IdPlatillo = model.IdPlatillo,
        Cantidad = model.Cantidad,
        Subtotal = model.Subtotal
    };

    public static DetallePedidoModel ToModel(this DetallePedido entity) => new()
    {
        IdDetalle = entity.IdDetalle,
        IdPedido = entity.IdPedido,
        IdPlatillo = entity.IdPlatillo,
        Cantidad = entity.Cantidad,
        Subtotal = entity.Subtotal
    };
}
