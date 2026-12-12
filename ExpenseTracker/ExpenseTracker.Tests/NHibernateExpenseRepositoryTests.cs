using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Configuration;
using ExpenseTracker.Infrastructure.Data.NHibernate;
using Microsoft.Extensions.Options;

namespace ExpenseTracker.Tests;

public class NHibernateExpenseRepositoryTests
{
    [Fact]
    public async Task CrudOperations_WorkWithSqlite()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"expenses-{Guid.NewGuid():N}.db");

        try
        {
            using var repository = CreateRepository(databasePath);
            var expense = new Expense
            {
                Description = "Lunch",
                Amount = 15.75m,
                Category = ExpenseCategory.Food,
                Currency = "USD",
                ExpenseDate = new DateTime(2026, 12, 12),
                CreatedAt = new DateTime(2026, 12, 12),
            };

            var id = await repository.AddExpense(expense);
            var created = await repository.GetByIdAsync(id);

            Assert.NotNull(created);
            Assert.Equal(ExpenseCategory.Food, created.Category);
            Assert.Equal("Lunch", created.Description);

            created.Description = "Dinner";
            Assert.True(await repository.UpdateExpense(created));

            var updated = Assert.Single(await repository.GetAllAsync());
            Assert.Equal("Dinner", updated.Description);
            Assert.NotNull(updated.UpdatedAt);

            Assert.True(await repository.DeleteExpense(id));
            Assert.Null(await repository.GetByIdAsync(id));
        }
        finally
        {
            if (File.Exists(databasePath))
            {
                File.Delete(databasePath);
            }
        }
    }

    private static NHibernateExpenseRepository CreateRepository(string databasePath)
    {
        var connectionStrings = Options.Create(
            new ConnectionStringsOptions { SQLite = $"Data Source={databasePath}" }
        );
        var dataAccess = Options.Create(new DataAccess { DataBase = "SQLite" });
        return new NHibernateExpenseRepository(connectionStrings, dataAccess);
    }
}
