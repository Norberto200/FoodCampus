using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Application.DTOs;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Services;

public class RestauranteService(IRestauranteRepository repository)
{
    public async Task<int> RegistrarRestauranteAsync(RegistrarRestauranteRequest request)
    {
        var restaurante = new Restaurante
        {
            Nombre = request.Nombre,
            Especialidad = request.Especialidad,
            HoraApertura = request.HoraApertura,
            HoraCierre = request.HoraCierre
        };

        return await repository.AddAsync(restaurante);
    }

    public async Task<IEnumerable<Restaurante>> ConsultarRestaurantesAsync()
    {
        return await repository.GetAllAsync();
    }

    public async Task<Restaurante?> ConsultarRestaurantePorIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }
}
