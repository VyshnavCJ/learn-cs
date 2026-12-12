using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Application.Services;
using ExpenseTracker.ConsoleApp;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Tests;

public class ExpenseConsoleMenuTests
{
    [Fact]
    public async Task Menu_CanAddAndListExpenses()
    {
        var repository = new InMemoryExpenseRepository();
        var service = new ExpenseService(repository);
        using var input = new StringReader("2\nLunch\n15.75\nFood\nUSD\n2026-12-12\n1\n0\n");
        using var output = new StringWriter();
        var menu = new ExpenseConsoleMenu(service, input, output);

        await menu.RunAsync();

        Assert.Contains("Added expense #1.", output.ToString());
        Assert.Contains("#1 | 2026-12-12 | Lunch | Food", output.ToString());
        Assert.Single(repository.Expenses);
        Assert.NotEqual(default, repository.Expenses[0].CreatedAt);
    }

    [Fact]
    public async Task Menu_RejectsInvalidAmountWithoutAddingExpense()
    {
        var repository = new InMemoryExpenseRepository();
        var menu = new ExpenseConsoleMenu(
            new ExpenseService(repository),
            new StringReader("2\nLunch\ninvalid\n0\n"),
            new StringWriter()
        );

        await menu.RunAsync();

        Assert.Empty(repository.Expenses);
    }

    [Fact]
    public async Task Menu_CanUpdateAndDeleteExpenses()
    {
        var repository = new InMemoryExpenseRepository();
        var input = new StringReader(
            "2\nLunch\n15.75\nFood\nUSD\n2026-12-12\n" +
            "3\n1\nDinner\n20.00\nFood\nUSD\n2026-12-13\n" +
            "4\n1\n0\n"
        );
        using var output = new StringWriter();
        var menu = new ExpenseConsoleMenu(new ExpenseService(repository), input, output);

        await menu.RunAsync();

        Assert.Contains("Updated expense #1.", output.ToString());
        Assert.Contains("Deleted expense #1.", output.ToString());
        Assert.Empty(repository.Expenses);
    }

    private sealed class InMemoryExpenseRepository : IExpenseRepository
    {
        private int _nextId = 1;
        public List<Expense> Expenses { get; } = [];

        public Task<IEnumerable<Expense>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Expense>>(Expenses.ToList());
        }

        public Task<Expense?> GetByIdAsync(int id)
        {
            return Task.FromResult(Expenses.FirstOrDefault(expense => expense.Id == id));
        }

        public Task<int> AddExpense(Expense expense)
        {
            expense.Id = _nextId++;
            Expenses.Add(expense);
            return Task.FromResult(expense.Id);
        }

        public Task<bool> UpdateExpense(Expense expense)
        {
            var index = Expenses.FindIndex(existing => existing.Id == expense.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            Expenses[index] = expense;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteExpense(int id)
        {
            var expense = Expenses.FirstOrDefault(existing => existing.Id == id);
            return Task.FromResult(expense is not null && Expenses.Remove(expense));
        }
    }
}
