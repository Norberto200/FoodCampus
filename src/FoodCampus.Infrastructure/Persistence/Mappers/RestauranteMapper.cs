using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Models;

namespace FoodCampus.Infrastructure.Persistence.Mappers;

public static class RestauranteMapper
{
    public static Restaurante ToDomain(this RestauranteModel model) => new()
    {
        Id = model.Id,
        Nombre = model.Nombre,
        Especialidad = model.Especialidad,
        HoraApertura = TimeOnly.FromTimeSpan(model.HoraApertura),
        HoraCierre = TimeOnly.FromTimeSpan(model.HoraCierre)
    };

    public static RestauranteModel ToModel(this Restaurante entity) => new()
    {
        Id = entity.Id,
        Nombre = entity.Nombre,
        Especialidad = entity.Especialidad,
        HoraApertura = entity.HoraApertura.ToTimeSpan(),
        HoraCierre = entity.HoraCierre.ToTimeSpan()
    };
}
