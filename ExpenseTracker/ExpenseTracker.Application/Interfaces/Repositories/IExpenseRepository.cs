using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces.Repositories;

public interface IExpenseRepository
{
    Task<IEnumerable<Expense>> GetAllAsync();
    Task<Expense?> GetByIdAsync(int id);
    Task<int> AddExpense(Expense expense);
    Task<bool> UpdateExpense(Expense expense);
    Task<bool> DeleteExpense(int id);
}
