using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Configuration;
using ExpenseTracker.Infrastructure.Data.ADO.NET;
using Microsoft.Extensions.Options;

namespace ExpenseTracker.Tests;

public class AdoNetExpenseRepositoryTests
{
    [Fact]
    public async Task CrudOperations_WorkWithSqlite()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"expenses-{Guid.NewGuid():N}.db");

        try
        {
            var connectionStrings = Options.Create(
                new ConnectionStringsOptions { SQLite = $"Data Source={databasePath}" }
            );
            var repository = (IExpenseRepository)new AdoNetExpenseRepository(connectionStrings);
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
            Assert.True(id > 0);

            var created = await repository.GetByIdAsync(id);
            Assert.NotNull(created);
            Assert.Equal("Lunch", created.Description);

            created.Description = "Dinner";
            Assert.True(await repository.UpdateExpense(created));
            Assert.Equal("Dinner", (await repository.GetAllAsync()).Single().Description);

            Assert.True(await repository.DeleteExpense(id));
            Assert.Empty(await repository.GetAllAsync());
        }
        finally
        {
            if (File.Exists(databasePath))
            {
                File.Delete(databasePath);
            }
        }
    }
}
