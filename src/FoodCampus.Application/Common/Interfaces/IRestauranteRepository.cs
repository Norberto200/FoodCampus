using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Common.Interfaces;

public interface IRestauranteRepository
{
    Task<int> AddAsync(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(int id);
}
