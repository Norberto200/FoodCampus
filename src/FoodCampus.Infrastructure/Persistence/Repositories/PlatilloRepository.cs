using Dapper;
using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Mappers;
using FoodCampus.Infrastructure.Persistence.Models;
using Microsoft.Data.SqlClient;

namespace FoodCampus.Infrastructure.Persistence.Repositories;

public class PlatilloRepository(string connectionString) : IPlatilloRepository
{
    public async Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId)
    {
        const string sql = "SELECT * FROM dbo.Platillo WHERE IdRestaurante = @IdRestaurante AND Activo = 1";

        using var connection = new SqlConnection(connectionString);
        var models = await connection.QueryAsync<PlatilloModel>(sql, new { IdRestaurante = restauranteId });
        
        return models.Select(m => m.ToDomain());
    }

    public async Task<Platillo?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM dbo.Platillo WHERE Id = @Id";

        using var connection = new SqlConnection(connectionString);
        var model = await connection.QueryFirstOrDefaultAsync<PlatilloModel>(sql, new { Id = id });
        
        return model?.ToDomain();
    }

    public async Task<int> AddAsync(Platillo platillo)
    {
        const string sql = @"
            INSERT INTO dbo.Platillo (IdRestaurante, Nombre, Precio, Activo)
            VALUES (@IdRestaurante, @Nombre, @Precio, @Activo);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var connection = new SqlConnection(connectionString);
        var model = platillo.ToModel();
        
        return await connection.ExecuteScalarAsync<int>(sql, model);
    }
}
