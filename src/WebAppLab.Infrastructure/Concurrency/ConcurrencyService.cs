using WebAppLab.Application.Common.Interfaces;

namespace WebAppLab.Infrastructure.Concurrency;

public class ConcurrencyService : IConcurrencyService
{
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public async Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            await action();
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
