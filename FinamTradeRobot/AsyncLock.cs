namespace FinamTradeRobot;

public class AsyncLock : IDisposable
{
    private readonly SemaphoreSlim _semaphore;
    private readonly SemaphoreSlimReleaser _releaser;

    public AsyncLock()
    {
        _semaphore = new SemaphoreSlim(1, 1);
        _releaser = new SemaphoreSlimReleaser(_semaphore);
    }

    public IDisposable Lock()
    {
        _semaphore.Wait();

        return _releaser;
    }

    public async Task<IDisposable> LockAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);

        return _releaser;
    }

    public void Dispose() => _semaphore.Dispose();

    private class SemaphoreSlimReleaser(SemaphoreSlim semaphore) : IDisposable
    {
        public void Dispose() => semaphore.Release();
    }
}