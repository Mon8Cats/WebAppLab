namespace WebAppLab.Application.Mediators;

public interface IRequest : IRequest<Unit> { }
public interface IRequest<out TResponse> { }
