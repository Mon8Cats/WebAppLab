namespace WebAppLab.Application.Mediators;
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse> // Constrain TRequest to be any IRequest
{
    Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
