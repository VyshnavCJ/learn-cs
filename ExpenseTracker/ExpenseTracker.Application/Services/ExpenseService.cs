using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.Services;

public sealed class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;

    public ExpenseService(IExpenseRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public Task<IEnumerable<Expense>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Expense?> GetByIdAsync(int id)
    {
        ValidateId(id);
        return _repository.GetByIdAsync(id);
    }

    public Task<int> AddAsync(Expense expense)
    {
        ValidateExpense(expense);
        expense.CreatedAt = DateTime.UtcNow;
        return _repository.AddExpense(expense);
    }

    public Task<bool> UpdateAsync(Expense expense)
    {
        ValidateExpense(expense);
        ValidateId(expense.Id);
        expense.UpdatedAt = DateTime.UtcNow;
        return _repository.UpdateExpense(expense);
    }

    public Task<bool> DeleteAsync(int id)
    {
        ValidateId(id);
        return _repository.DeleteExpense(id);
    }

    private static void ValidateExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);
        if (string.IsNullOrWhiteSpace(expense.Description))
        {
            throw new ArgumentException("Description is required.", nameof(expense));
        }

        if (expense.Amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.", nameof(expense));
        }

        if (!Enum.IsDefined(typeof(ExpenseCategory), expense.Category))
        {
            throw new ArgumentException("A valid expense category is required.", nameof(expense));
        }

        if (string.IsNullOrWhiteSpace(expense.Currency))
        {
            throw new ArgumentException("Currency is required.", nameof(expense));
        }

        if (expense.ExpenseDate == default)
        {
            throw new ArgumentException("Expense date is required.", nameof(expense));
        }
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");
        }
    }
}
