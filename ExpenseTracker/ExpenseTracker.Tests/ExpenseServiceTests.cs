using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Tests;

public class ExpenseServiceTests
{
    [Fact]
    public void Constructor_WithNullRepository_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ExpenseService(null!));
    }

    [Fact]
    public async Task AddAsync_SetsCreatedAtAndAddsValidExpense()
    {
        var repository = new RecordingExpenseRepository();
        var service = new ExpenseService(repository);
        var expense = ValidExpense();
        var before = DateTime.UtcNow;

        var id = await service.AddAsync(expense);

        Assert.Equal(42, id);
        Assert.NotEqual(default, expense.CreatedAt);
        Assert.True(expense.CreatedAt >= before);
        Assert.Same(expense, repository.AddedExpense);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_WithBlankDescription_Throws(string description)
    {
        var service = new ExpenseService(new RecordingExpenseRepository());
        var expense = ValidExpense();
        expense.Description = description;

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(expense));

        Assert.Equal("expense", exception.ParamName);
        Assert.Contains("Description", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_SetsUpdatedAtAndValidatesId()
    {
        var repository = new RecordingExpenseRepository();
        var service = new ExpenseService(repository);
        var expense = ValidExpense();
        expense.Id = 7;

        Assert.True(await service.UpdateAsync(expense));
        Assert.NotEqual(default, expense.UpdatedAt);
        Assert.Same(expense, repository.UpdatedExpense);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetByIdAsync_WithInvalidId_Throws(int id)
    {
        var service = new ExpenseService(new RecordingExpenseRepository());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetByIdAsync(id));
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_DelegatesToRepository()
    {
        var repository = new RecordingExpenseRepository { DeleteResult = true };
        var service = new ExpenseService(repository);

        Assert.True(await service.DeleteAsync(12));
        Assert.Equal(12, repository.DeletedId);
    }

    private static Expense ValidExpense()
    {
        return new Expense
        {
            Description = "Groceries",
            Amount = 25.50m,
            Category = ExpenseCategory.Food,
            Currency = "USD",
            ExpenseDate = new DateTime(2026, 12, 12),
        };
    }

    private sealed class RecordingExpenseRepository : IExpenseRepository
    {
        public Expense? AddedExpense { get; private set; }
        public Expense? UpdatedExpense { get; private set; }
        public int DeletedId { get; private set; }
        public bool DeleteResult { get; set; }

        public Task<IEnumerable<Expense>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Expense>>([]);
        }

        public Task<Expense?> GetByIdAsync(int id)
        {
            return Task.FromResult<Expense?>(null);
        }

        public Task<int> AddExpense(Expense expense)
        {
            AddedExpense = expense;
            return Task.FromResult(42);
        }

        public Task<bool> UpdateExpense(Expense expense)
        {
            UpdatedExpense = expense;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteExpense(int id)
        {
            DeletedId = id;
            return Task.FromResult(DeleteResult);
        }
    }
}
