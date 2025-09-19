using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace WebAppLab.Application.Mediators;

public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        // Get the runtime type of the specific request (e.g., GetUserFeedbacksByAppNameQuery)
        Type requestType = request.GetType();
        // Get the runtime type of the expected response (e.g., List<UserFeedbackDto>)
        Type responseType = typeof(TResponse);

        // Construct the generic type for the IRequestHandler interface for this specific request/response
        Type handlerInterfaceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

        // Retrieve the concrete handler instance from the dependency injection container
        // GetRequiredService will throw an exception if no handler is registered for this type
        object handlerInstance = _serviceProvider.GetRequiredService(handlerInterfaceType);

        // Find the specific 'Handle' method on the handler instance using reflection
        // We need to specify the parameter types to get the correct overload (TRequest, CancellationToken)
        MethodInfo handleMethod = handlerInterfaceType.GetMethod("Handle", new[] { requestType, typeof(CancellationToken) });

        if (handleMethod == null)
        {
            throw new InvalidOperationException(
                $"Handle method not found on handler type {handlerInterfaceType.Name} " +
                $"with signature Handle({requestType.Name}, CancellationToken). " +
                $"Ensure your IRequestHandler implementation matches this signature."
            );
        }

        // Define the core handler delegate that invokes the Handle method using reflection.
        // This bypasses the dynamic binder issues by explicitly calling the method.
        RequestHandlerDelegate<TResponse> coreHandlerDelegate = async () =>
        {
            // Invoke the Handle method on the handlerInstance, passing the request and cancellationToken.
            // The result of Invoke is an object, which we cast to Task<TResponse> and then await.
            Task<TResponse> resultTask = (Task<TResponse>)handleMethod.Invoke(handlerInstance, new object[] { request, cancellationToken });
            return await resultTask;
        };

        // Initialize the 'next' delegate for the pipeline with the core handler.
        RequestHandlerDelegate<TResponse> next = coreHandlerDelegate;

        // Retrieve and chain all pipeline behaviors applicable to this request/response type.
        // Behaviors are executed in reverse order of registration so that the first registered
        // behavior is the outermost wrapper.
        var pipelineBehaviors = _serviceProvider
            .GetServices(typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType))
            // Cast each retrieved behavior to the specific generic type expected by the pipeline.
            .Cast<IPipelineBehavior<IRequest<TResponse>, TResponse>>()
            .ToList();

        foreach (var behavior in pipelineBehaviors.AsEnumerable().Reverse())
        {
            // Capture the 'behavior' variable to avoid closure issues in the lambda.
            var capturedBehavior = behavior;
            // Wrap the current 'next' delegate with the current behavior's Handle method.
            // The behavior's Handle method will eventually call its 'next' (which is the wrapped delegate).
            next = () => capturedBehavior.Handle(request, next, cancellationToken);
        }

        // Execute the entire pipeline, starting with the outermost behavior (or the core handler if no behaviors).
        return await next();
    }
}

