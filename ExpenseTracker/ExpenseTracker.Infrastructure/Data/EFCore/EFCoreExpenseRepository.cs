using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ExpenseTracker.Infrastructure.Data.EFCore;

public sealed class EFCoreExpenseRepository : IExpenseRepository
{
    private readonly DbContextOptions<ExpenseTrackerDbContext> _contextOptions;

    public EFCoreExpenseRepository(
        IOptions<ConnectionStringsOptions> connectionStrings,
        IOptions<DataAccess> dataAccess
    )
    {
        ArgumentNullException.ThrowIfNull(connectionStrings);
        ArgumentNullException.ThrowIfNull(dataAccess);

        var (connectionString, schemaResourceName) = GetDatabaseSettings(
            connectionStrings.Value,
            dataAccess.Value.DataBase
        );
        var optionsBuilder = new DbContextOptionsBuilder<ExpenseTrackerDbContext>();

        if (string.Equals(dataAccess.Value.DataBase, "SQLite", StringComparison.OrdinalIgnoreCase))
        {
            optionsBuilder.UseSqlite(connectionString);
        }
        else
        {
            optionsBuilder.UseSqlServer(connectionString);
        }

        _contextOptions = optionsBuilder.Options;
        InitializeDatabase(schemaResourceName);
    }

    public async Task<int> AddExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        await using var context = CreateContext();
        context.Expenses.Add(expense);
        await context.SaveChangesAsync();
        return expense.Id;
    }

    public async Task<bool> DeleteExpense(int id)
    {
        await using var context = CreateContext();
        var expense = await context.Expenses.FindAsync(id);
        if (expense is null)
        {
            return false;
        }

        context.Expenses.Remove(expense);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        await using var context = CreateContext();
        return await context.Expenses.OrderBy(expense => expense.Id).ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int id)
    {
        await using var context = CreateContext();
        return await context.Expenses.FindAsync(id);
    }

    public async Task<bool> UpdateExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        await using var context = CreateContext();
        var storedExpense = await context.Expenses.FindAsync(expense.Id);
        if (storedExpense is null)
        {
            return false;
        }

        storedExpense.Description = expense.Description;
        storedExpense.Amount = expense.Amount;
        storedExpense.Category = expense.Category;
        storedExpense.Currency = expense.Currency;
        storedExpense.ExpenseDate = expense.ExpenseDate;
        storedExpense.UpdatedAt = expense.UpdatedAt ?? DateTime.UtcNow;

        await context.SaveChangesAsync();
        return true;
    }

    private ExpenseTrackerDbContext CreateContext()
    {
        return new ExpenseTrackerDbContext(_contextOptions);
    }

    private static (string ConnectionString, string SchemaResourceName) GetDatabaseSettings(
        ConnectionStringsOptions connectionStrings,
        string database
    )
    {
        if (string.Equals(database, "SQLite", StringComparison.OrdinalIgnoreCase))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.SQLite);
            return (
                connectionStrings.SQLite,
                "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.sql"
            );
        }

        if (string.Equals(database, "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.SqlServer);
            return (
                connectionStrings.SqlServer,
                "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.SqlServer.sql"
            );
        }

        throw new NotSupportedException($"EF Core does not support database '{database}'.");
    }

    private void InitializeDatabase(string schemaResourceName)
    {
        using var schemaStream =
            typeof(EFCoreExpenseRepository).Assembly.GetManifestResourceStream(schemaResourceName)
            ?? throw new InvalidOperationException(
                $"Embedded database schema '{schemaResourceName}' was not found."
            );
        using var schemaReader = new StreamReader(schemaStream);
        using var context = CreateContext();
        context.Database.ExecuteSqlRaw(schemaReader.ReadToEnd());
    }
}
