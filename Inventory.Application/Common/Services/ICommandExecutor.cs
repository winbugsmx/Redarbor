using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Common.Services
{
    public interface ICommandExecutor
    {
        Task<TResult> ExecuteAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
    }
}





