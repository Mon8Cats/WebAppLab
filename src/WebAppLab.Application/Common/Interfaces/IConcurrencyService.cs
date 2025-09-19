namespace WebAppLab.Application.Common.Interfaces;

public interface IConcurrencyService
{
    Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken);
}
