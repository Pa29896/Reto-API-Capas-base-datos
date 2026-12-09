using RetoPedidos.Models;
using RetoPedidos.Repositories;
using Microsoft.Data.SqlClient;

namespace Examen.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connection;

    public PedidoRepository(IConfiguration configuration)
    {
        _connection = configuration.GetConnectionString("PedidosDB") ?? "Not found";
    }

    public async Task<List<Pedido>> GetAllAsync()
    {
        var pedidos = new List<Pedido>();

        using (var connection = new SqlConnection(_connection))
        {
            await connection.OpenAsync();

            string query = "SELECT id, Cliente, Importe, Cantidad FROM Pedidos";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var pedido = new Pedido
                        {
                            Id = reader.GetInt32(0),
                            Cliente = reader.GetString(1),
                            Importe = reader.GetDecimal(2),
                            Cantidad = reader.GetInt32(3)
                        };
                    }
                }
            }
        }

        return pedidos;
    }

    public async Task<Pedido> GetByIdAsync(int id)
    {
        Pedido pedido = null;

        using (var connection = new SqlConnection(_connection))
        {
            await connection.OpenAsync();

            string query = "SELECT id, Cliente, Importe, Cantidad FROM Pedidos WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        pedido = new Pedido
                        {
                            Id = reader.GetInt32(0),
                            Cliente = reader.GetString(1),
                            Importe = reader.GetDecimal(2),
                            Cantidad = reader.GetInt32(3)
                        };
                    }
                }
            }
        }

        return pedido;
    }

    public async Task AddAsync(Pedido pedido)
    {
        using (var connection = new SqlConnection(_connection))
        {
            await connection.OpenAsync();

            string query = "INSERT INTO Bebida (Cliente, Importe, Cantidad) VALUES (@Cliente, @Importe, @Cantidad)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                command.Parameters.AddWithValue("@Importe", pedido.Importe);
                command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Pedido pedido)
    {
        using (var connection = new SqlConnection(_connection))
        {
            await connection.OpenAsync();

            string query = "UPDATE Pedido SET Cliente = @Cliente, Importe = @Importe, Cantidad = @Cantidad WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", pedido.Id);
                command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                command.Parameters.AddWithValue("@Importe", pedido.Importe);
                command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connection))
        {
            await connection.OpenAsync();

            string query = "DELETE FROM Pedido WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    Task<int> IPedidoRepository.AddAsync(Pedido pedido)
    {
        throw new NotImplementedException();
    }

    Task<bool> IPedidoRepository.UpdateAsync(Pedido pedido)
    {
        throw new NotImplementedException();
    }

    Task<bool> IPedidoRepository.DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        throw new NotImplementedException();
    }
}