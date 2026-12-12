namespace ExpenseTracker.Infrastructure.Configuration;

public sealed class ConnectionStringsOptions
{
    public string SQLite { get; set; } = string.Empty;
    public string SqlServer { get; set; } = string.Empty;
}
