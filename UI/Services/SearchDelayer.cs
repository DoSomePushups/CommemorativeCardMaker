namespace UI;

internal sealed class SearchDelayer(int delayMilliseconds = 250)
{
    private CancellationTokenSource? _cancellation;

    public async Task RunAsync(Func<Task> action)
    {
        _cancellation?.Cancel();
        _cancellation = new CancellationTokenSource();
        var token = _cancellation.Token;

        try
        {
            await Task.Delay(delayMilliseconds, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        await action();
    }
}