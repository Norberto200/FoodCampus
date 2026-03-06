using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Application.DTOs;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Services;

public class PlatilloService(IPlatilloRepository repository)
{
    public async Task<IEnumerable<Platillo>> ConsultarPlatillosPorRestauranteAsync(int restauranteId)
    {
        return await repository.GetByRestauranteIdAsync(restauranteId);
    }

    public async Task<int> RegistrarPlatilloAsync(RegistrarPlatilloRequest request)
    {
        var platillo = new Platillo
        {
            IdRestaurante = request.IdRestaurante,
            Nombre = request.Nombre,
            Precio = request.Precio
        };

        return await repository.AddAsync(platillo);
    }

    public async Task<Platillo?> ConsultarPlatilloPorIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }
}
