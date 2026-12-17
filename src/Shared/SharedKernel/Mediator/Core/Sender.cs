using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Mediator.Abstractions;
using System.Collections.Concurrent;
using System.Reflection;

namespace SharedKernel.Mediator.Core;

public sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, Func<object, IServiceProvider, CancellationToken, Task<object?>>> Cache = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var dispatcher = Cache.GetOrAdd(request.GetType(), static requestType =>
        {
            var responseType = requestType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
                .GetGenericArguments()[0];

            var method = typeof(Sender)
                .GetMethod(nameof(SendCore), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(requestType, responseType);

            return method.CreateDelegate<Func<object, IServiceProvider, CancellationToken, Task<object?>>>();
        });

        return Cast<TResponse>(dispatcher(request, serviceProvider, cancellationToken));
    }

    public Task Send(IRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var handlerType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());
        dynamic handler = serviceProvider.GetRequiredService(handlerType);
        return handler.Handle((dynamic)request, cancellationToken);
    }

    private static async Task<object?> SendCore<TRequest, TResponse>(
        object request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        return await handler.Handle((TRequest)request, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<T> Cast<T>(Task<object?> task) => (T)(await task.ConfigureAwait(false))!;
}