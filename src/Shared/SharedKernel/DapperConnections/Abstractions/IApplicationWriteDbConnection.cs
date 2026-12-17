using System.Data;

namespace SharedKernel.DapperConnections.Abstractions;

public interface IApplicationWriteDbConnection
{
    Task<int> ExecuteAsync
    (
        string sql, 
        object? param = null,
        IDbTransaction? transaction = null, 
        CancellationToken cancellationToken = default
    );
}