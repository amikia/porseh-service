using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SharedKernel.DapperConnections.Abstractions;
using System.Data;

namespace SharedKernel.DapperConnections.Implementations;

public class ApplicationWriteDbConnection : IApplicationWriteDbConnection
{
    private readonly IDbConnection _connection;
    public ApplicationWriteDbConnection(IConfiguration configuration)
    {
        _connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
    }
    public async Task<int> ExecuteAsync(string sql, object? param = null, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        return await _connection.ExecuteAsync(sql, param, transaction);
    }
}