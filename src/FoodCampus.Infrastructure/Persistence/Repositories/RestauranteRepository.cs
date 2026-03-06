using Dapper;
using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Mappers;
using FoodCampus.Infrastructure.Persistence.Models;
using Microsoft.Data.SqlClient;

namespace FoodCampus.Infrastructure.Persistence.Repositories;

public class RestauranteRepository(string connectionString) : IRestauranteRepository
{
    public async Task<int> AddAsync(Restaurante restaurante)
    {
        const string sql = @"
            INSERT INTO dbo.Restaurante (Nombre, Especialidad, HoraApertura, HoraCierre)
            VALUES (@Nombre, @Especialidad, @HoraApertura, @HoraCierre);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var model = restaurante.ToModel();
        
        using var connection = new SqlConnection(connectionString);
        return await connection.ExecuteScalarAsync<int>(sql, model);
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        const string sql = "SELECT * FROM dbo.Restaurante";

        using var connection = new SqlConnection(connectionString);
        var models = await connection.QueryAsync<RestauranteModel>(sql);
        
        return models.Select(m => m.ToDomain());
    }

    public async Task<Restaurante?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM dbo.Restaurante WHERE Id = @Id";

        using var connection = new SqlConnection(connectionString);
        var model = await connection.QueryFirstOrDefaultAsync<RestauranteModel>(sql, new { Id = id });
        
        return model?.ToDomain();
    }
}
