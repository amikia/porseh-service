using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SharedKernel.DapperConnections.Abstractions;
using System.Data;
using static Dapper.SqlMapper;

namespace SharedKernel.DapperConnections.Implementations;

public class ApplicationReadDbConnection : IApplicationReadDbConnection
{
    private readonly IDbConnection connection;
    public ApplicationReadDbConnection(IConfiguration configuration)
    {
        connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
    }
    public async Task<List<T>> QueryAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text, CancellationToken cancellationToken = default)
    {
        return (await connection.QueryAsync<T>(sql, param, transaction, commandType: commandType)).AsList();
    }

    public async Task<T?> QueryScalarAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text, CancellationToken cancellationToken = default)
    {
        return await connection.ExecuteScalarAsync<T>(sql, param, transaction, commandType: commandType);
    }

    public async Task<GridReader> QueryMultipleAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text, CancellationToken cancellationToken = default)
    {
        return await connection.QueryMultipleAsync(sql, param, transaction, commandType: commandType);
    }

    public async Task<T?> QuerySingleAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, CommandType commandType = CommandType.Text, CancellationToken cancellationToken = default)
    {
        return await connection.QuerySingleOrDefaultAsync<T?>(sql, param, transaction, commandType: commandType);
    }
}