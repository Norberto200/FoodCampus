using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Models;

namespace FoodCampus.Infrastructure.Persistence.Mappers;

public static class PlatilloMapper
{
    public static PlatilloModel ToModel(this Platillo entity)
    {
        return new PlatilloModel
        {
            Id = entity.Id,
            IdRestaurante = entity.IdRestaurante,
            Nombre = entity.Nombre,
            Precio = entity.Precio,
            Activo = entity.Activo
        };
    }

    public static Platillo ToDomain(this PlatilloModel model)
    {
        return new Platillo
        {
            Id = model.Id,
            IdRestaurante = model.IdRestaurante,
            Nombre = model.Nombre,
            Precio = model.Precio,
            Activo = model.Activo
        };
    }
}
