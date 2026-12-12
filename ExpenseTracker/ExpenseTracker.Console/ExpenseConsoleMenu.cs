using System.Globalization;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.ConsoleApp;

public sealed class ExpenseConsoleMenu
{
    private readonly IExpenseService _expenseService;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ExpenseConsoleMenu(
        IExpenseService expenseService,
        TextReader input,
        TextWriter output
    )
    {
        ArgumentNullException.ThrowIfNull(expenseService);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        _expenseService = expenseService;
        _input = input;
        _output = output;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            WriteMenu();
            var selection = _input.ReadLine();
            if (selection is null || selection.Trim() == "0")
            {
                return;
            }

            switch (selection.Trim())
            {
                case "1":
                    await ListExpensesAsync();
                    break;
                case "2":
                    await AddExpenseAsync();
                    break;
                case "3":
                    await UpdateExpenseAsync();
                    break;
                case "4":
                    await DeleteExpenseAsync();
                    break;
                default:
                    _output.WriteLine("Choose a valid menu option.");
                    break;
            }
        }
    }

    private async Task ListExpensesAsync()
    {
        var expenses = (await _expenseService.GetAllAsync()).ToList();
        if (expenses.Count == 0)
        {
            _output.WriteLine("No expenses found.");
            return;
        }

        foreach (var expense in expenses)
        {
            _output.WriteLine(
                $"#{expense.Id} | {expense.ExpenseDate:yyyy-MM-dd} | {expense.Description} | " +
                $"{expense.Category} | {expense.Amount:F2} {expense.Currency}"
            );
        }
    }

    private async Task AddExpenseAsync()
    {
        var expense = ReadExpense();
        if (expense is null)
        {
            return;
        }

        try
        {
            var id = await _expenseService.AddAsync(expense);
            _output.WriteLine($"Added expense #{id}.");
        }
        catch (ArgumentException exception)
        {
            _output.WriteLine($"Could not add expense: {exception.Message}");
        }
    }

    private async Task UpdateExpenseAsync()
    {
        var id = ReadId("Expense ID to update: ");
        if (id is null)
        {
            return;
        }

        var existingExpense = await _expenseService.GetByIdAsync(id.Value);
        if (existingExpense is null)
        {
            _output.WriteLine($"Expense #{id} was not found.");
            return;
        }

        var updatedExpense = ReadExpense();
        if (updatedExpense is null)
        {
            return;
        }

        updatedExpense.Id = id.Value;
        try
        {
            if (await _expenseService.UpdateAsync(updatedExpense))
            {
                _output.WriteLine($"Updated expense #{id}.");
            }
            else
            {
                _output.WriteLine($"Expense #{id} was not found.");
            }
        }
        catch (ArgumentException exception)
        {
            _output.WriteLine($"Could not update expense: {exception.Message}");
        }
    }

    private async Task DeleteExpenseAsync()
    {
        var id = ReadId("Expense ID to delete: ");
        if (id is null)
        {
            return;
        }

        var deleted = await _expenseService.DeleteAsync(id.Value);
        _output.WriteLine(deleted ? $"Deleted expense #{id}." : $"Expense #{id} was not found.");
    }

    private Expense? ReadExpense()
    {
        _output.Write("Description: ");
        var description = _input.ReadLine();
        if (string.IsNullOrWhiteSpace(description))
        {
            _output.WriteLine("Description is required.");
            return null;
        }

        _output.Write("Amount: ");
        if (!decimal.TryParse(_input.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
        {
            _output.WriteLine("Enter a valid amount.");
            return null;
        }

        _output.Write($"Category ({string.Join(", ", Enum.GetNames<ExpenseCategory>())}): ");
        var categoryText = _input.ReadLine();
        if (
            !Enum.TryParse<ExpenseCategory>(categoryText, ignoreCase: true, out var category)
            || !Enum.IsDefined(typeof(ExpenseCategory), category)
        )
        {
            _output.WriteLine("Enter a valid category.");
            return null;
        }

        _output.Write("Currency [INR]: ");
        var currency = _input.ReadLine();
        if (currency is null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            currency = "INR";
        }

        _output.Write("Expense date (yyyy-MM-dd): ");
        if (
            !DateTime.TryParseExact(
                _input.ReadLine(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var expenseDate
            )
        )
        {
            _output.WriteLine("Enter a valid date.");
            return null;
        }

        return new Expense
        {
            Description = description.Trim(),
            Amount = amount,
            Category = category,
            Currency = currency.Trim().ToUpperInvariant(),
            ExpenseDate = expenseDate,
        };
    }

    private int? ReadId(string prompt)
    {
        _output.Write(prompt);
        if (!int.TryParse(_input.ReadLine(), out var id) || id <= 0)
        {
            _output.WriteLine("Enter a valid positive expense ID.");
            return null;
        }

        return id;
    }

    private void WriteMenu()
    {
        _output.WriteLine();
        _output.WriteLine("=== Expense Tracker ===");
        _output.WriteLine("1. List expenses");
        _output.WriteLine("2. Add expense");
        _output.WriteLine("3. Update expense");
        _output.WriteLine("4. Delete expense");
        _output.WriteLine("0. Exit");
        _output.Write("Select an option: ");
    }
}
