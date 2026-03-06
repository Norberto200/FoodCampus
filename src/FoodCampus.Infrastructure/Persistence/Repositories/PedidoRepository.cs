using Dapper;
using FoodCampus.Application.Common.Interfaces;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Persistence.Mappers;
using FoodCampus.Infrastructure.Persistence.Models;
using Microsoft.Data.SqlClient;

namespace FoodCampus.Infrastructure.Persistence.Repositories;

public class PedidoRepository(string connectionString) : IPedidoRepository
{
    public async Task<int> CreateAsync(Pedido pedido)
    {
        const string sqlPedido = @"
            INSERT INTO dbo.Pedido (IdUsuario, FechaHora, CostoEnvio)
            VALUES (@IdUsuario, @FechaHora, @CostoEnvio);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        const string sqlDetalle = @"
            INSERT INTO dbo.DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal)
            VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            var pedidoId = await connection.ExecuteScalarAsync<int>(sqlPedido, pedido.ToModel(), transaction);
            
            foreach (var detalle in pedido.Detalles)
            {
                detalle.IdPedido = pedidoId;
                await connection.ExecuteAsync(sqlDetalle, detalle.ToModel(), transaction);
            }

            await transaction.CommitAsync();
            return pedidoId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<Pedido>> GetByUserIdAsync(int idUsuario)
    {
        const string sql = @"
            SELECT p.*, d.* 
            FROM dbo.Pedido p
            LEFT JOIN dbo.DetallePedido d ON p.IdPedido = d.IdPedido
            WHERE p.IdUsuario = @IdUsuario";

        using var connection = new SqlConnection(connectionString);
        
        var pedidoDictionary = new Dictionary<int, Pedido>();

        await connection.QueryAsync<PedidoModel, DetallePedidoModel, Pedido>(
            sql,
            (pedidoModel, detalleModel) =>
            {
                if (!pedidoDictionary.TryGetValue(pedidoModel.IdPedido, out var pedido))
                {
                    pedido = pedidoModel.ToDomain();
                    pedidoDictionary.Add(pedido.IdPedido, pedido);
                }

                if (detalleModel != null)
                {
                    pedido.Detalles.Add(detalleModel.ToDomain());
                }

                return pedido;
            },
            new { IdUsuario = idUsuario },
            splitOn: "IdDetalle"
        );

        return pedidoDictionary.Values;
    }
}
