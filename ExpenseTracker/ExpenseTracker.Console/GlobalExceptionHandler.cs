using Microsoft.Extensions.Logging;

namespace ExpenseTracker.ConsoleApp;

public static class GlobalExceptionHandler
{
    public static void Handle(Exception exception, ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(exception);
        Environment.ExitCode = 1;

        if (logger is null)
        {
            Console.Error.WriteLine($"Application terminated unexpectedly: {exception}");
        }
        else
        {
            logger.LogCritical(exception, "Application terminated unexpectedly.");
        }
    }
}
