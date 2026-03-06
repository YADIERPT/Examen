using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain;
using Dapper;
using Microsoft.Data.SqlClient;
using Infrastructure.DataModels;
using Infrastructure.Mappers;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Repositories;

public class DbConnectionFactory(string connectionString)
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}

public class RestauranteRepository(DbConnectionFactory connectionFactory) : IRestauranteRepository
{
    public async Task<int> CreateAsync(Restaurante restaurante)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre); SELECT CAST(SCOPE_IDENTITY() as int);";
        var dbModel = restaurante.ToDb();
        return await db.ExecuteScalarAsync<int>(sql, dbModel);
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Restaurante";
        var results = await db.QueryAsync<RestauranteDb>(sql);
        return results.Select(r => r.ToDomain());
    }

    public async Task<Restaurante?> GetByIdAsync(int id)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Restaurante WHERE Id = @Id";
        var result = await db.QueryFirstOrDefaultAsync<RestauranteDb>(sql, new { Id = id });
        return result?.ToDomain();
    }
}

public class PlatilloRepository(DbConnectionFactory connectionFactory) : IPlatilloRepository
{
    public async Task<int> CreateAsync(Platillo platillo)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "INSERT INTO Platillo (IdRestaurante, Nombre, Precio, Disponible) VALUES (@IdRestaurante, @Nombre, @Precio, @Disponible); SELECT CAST(SCOPE_IDENTITY() as int);";
        var dbModel = platillo.ToDb();
        return await db.ExecuteScalarAsync<int>(sql, dbModel);
    }

    public async Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Platillo WHERE IdRestaurante = @IdRestaurante";
        var results = await db.QueryAsync<PlatilloDb>(sql, new { IdRestaurante = restauranteId });
        return results.Select(p => p.ToDomain());
    }

    public async Task<Platillo?> GetByIdAsync(int id)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Platillo WHERE IdPlatillo = @Id";
        var result = await db.QueryFirstOrDefaultAsync<PlatilloDb>(sql, new { Id = id });
        return result?.ToDomain();
    }
}

public class PedidoRepository(DbConnectionFactory connectionFactory) : IPedidoRepository
{
    public async Task<int> CreateWithDetailsAsync(Pedido pedido)
    {
        using var db = connectionFactory.CreateConnection();
        db.Open();
        using var transaction = db.BeginTransaction();
        try
        {
            const string sqlPedido = "INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES (@IdUsuario, @FechaHora, @CostoEnvio); SELECT CAST(SCOPE_IDENTITY() as int);";
            var pedidoDb = pedido.ToDb();
            var pedidoId = await db.ExecuteScalarAsync<int>(sqlPedido, pedidoDb, transaction);

            const string sqlDetalle = "INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";
            foreach (var detalle in pedido.Detalles)
            {
                var detalleDb = detalle.ToDb();
                detalleDb.IdPedido = pedidoId;
                await db.ExecuteAsync(sqlDetalle, detalleDb, transaction);
            }

            transaction.Commit();
            return pedidoId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<Pedido>> GetByUserIdAsync(int userId)
    {
        using var db = connectionFactory.CreateConnection();
        const string sql = @"
            SELECT p.*, d.* 
            FROM Pedido p 
            LEFT JOIN DetallePedido d ON p.IdPedido = d.IdPedido 
            WHERE p.IdUsuario = @UserId";
        
        var pedidoDictionary = new Dictionary<int, Pedido>();

        var results = await db.QueryAsync<PedidoDb, DetallePedidoDb, Pedido>(
            sql,
            (pedidoDb, detalleDb) =>
            {
                if (!pedidoDictionary.TryGetValue(pedidoDb.IdPedido, out var pedidoEntry))
                {
                    pedidoEntry = pedidoDb.ToDomain();
                    pedidoEntry.Detalles = new List<DetallePedido>();
                    pedidoDictionary.Add(pedidoEntry.IdPedido, pedidoEntry);
                }

                if (detalleDb != null)
                {
                    pedidoEntry.Detalles.Add(detalleDb.ToDomain());
                }

                return pedidoEntry;
            },
            new { UserId = userId },
            splitOn: "IdDetalle"
        );

        return pedidoDictionary.Values;
    }
}

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(new DbConnectionFactory(connectionString));
        services.AddScoped<IRestauranteRepository, RestauranteRepository>();
        services.AddScoped<IPlatilloRepository, PlatilloRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        return services;
    }
}
