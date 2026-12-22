using System.Diagnostics;
using System.Text;

namespace UI;

internal static class ErrorHandling
{
    public static void Subscribe()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args)
            => Log(args.ExceptionObject as Exception);

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            _ = ReportAsync(args.Exception);
            args.SetObserved();
        };
    }

    public static async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception error)
        {
            await ReportAsync(error);
        }
    }

    public static async Task ReportAsync(Exception error)
    {
        Log(error);

        if (Shell.Current is null)
            return;

        await MainThread.InvokeOnMainThreadAsync(()
            => Shell.Current.DisplayAlertAsync("Ошибка", Describe(error), "Закрыть"));
    }

    private static void Log(Exception? error)
        => Debug.WriteLine(error?.ToString() ?? "Unknown error");

    private static string Describe(Exception error)
    {
        var text = new StringBuilder();

        for (var current = error; current is not null; current = current.InnerException)
            text.AppendLine(current.Message);

        return text.ToString();
    }
}