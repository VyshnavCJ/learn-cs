using ExpenseTracker.ConsoleApp;

namespace ExpenseTracker.Tests;

public class GlobalExceptionHandlerTests
{
    [Fact]
    public void Handle_WritesExceptionAndSetsFailureExitCode()
    {
        var originalError = Console.Error;
        var originalExitCode = Environment.ExitCode;
        using var errorOutput = new StringWriter();
        var exception = new InvalidOperationException("Test failure.");

        try
        {
            Console.SetError(errorOutput);
            Environment.ExitCode = 0;

            GlobalExceptionHandler.Handle(exception);

            Assert.Equal(1, Environment.ExitCode);
            Assert.Contains(exception.ToString(), errorOutput.ToString());
        }
        finally
        {
            Console.SetError(originalError);
            Environment.ExitCode = originalExitCode;
        }
    }
}
