using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Common.Interfaces;

public interface IPlatilloRepository
{
    Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId);
    Task<Platillo?> GetByIdAsync(int id);
    Task<int> AddAsync(Platillo platillo);
}
