using System.Diagnostics;

namespace UI;

internal static class CrashLog
{
    public static void Subscribe()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args)
            => Log(args.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, args) => Log(args.Exception);
    }

    private static void Log(Exception? error)
        => Debug.WriteLine(error?.ToString() ?? "Unknown error");
}