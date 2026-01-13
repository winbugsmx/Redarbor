using System.Threading;
using System.Threading.Tasks;

namespace Inventory.Application.Common.Abstractions
{
    public interface ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult>
    {
        Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken);
    }
}






