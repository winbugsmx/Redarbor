using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Common.Services
{
    public interface IQueryExecutor
    {
        Task<TResult> ExecuteAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
    }
}





