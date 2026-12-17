using System.Data;
using static Dapper.SqlMapper;

namespace SharedKernel.DapperConnections.Abstractions;

public interface IApplicationReadDbConnection
{
    Task<List<T>> QueryAsync<T>
    (
        string sql, 
        object? param = null, 
        IDbTransaction? transaction = null, 
        CommandType commandType = CommandType.Text, 
        CancellationToken cancellationToken = default
    );

    Task<T?> QueryScalarAsync<T>
    (
        string sql, 
        object? param = null, 
        IDbTransaction? transaction = null, 
        CommandType commandType = CommandType.Text, 
        CancellationToken cancellationToken = default
    );
    
    Task<T?> QuerySingleAsync<T>
    (
        string sql, 
        object? param = null, 
        IDbTransaction? transaction = null, 
        CommandType commandType = CommandType.Text, 
        CancellationToken cancellationToken = default
    );
    
    Task<GridReader> QueryMultipleAsync<T>
    (
        string sql, 
        object? param = null, 
        IDbTransaction? transaction = null, 
        CommandType commandType = CommandType.Text, 
        CancellationToken cancellationToken = default
    );
}