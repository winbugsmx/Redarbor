using Microsoft.Extensions.DependencyInjection;
using Inventory.Application.Common.Services;
using System.Reflection;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICommandExecutor, CommandExecutor>();
            services.AddScoped<IQueryExecutor, QueryExecutor>();
            var assembly = Assembly.GetExecutingAssembly();
            var commandHandlers = assembly.GetTypes()
                .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)))
                .ToList();
            foreach (var handler in commandHandlers)
            {
                var interfaceType = handler.GetInterfaces().First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));
                services.AddScoped(interfaceType, handler);
            }
            var queryHandlers = assembly.GetTypes()
                .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
                .ToList();
            foreach (var handler in queryHandlers)
            {
                var interfaceType = handler.GetInterfaces().First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>));
                services.AddScoped(interfaceType, handler);
            }
            return services;
        }
    }
}





