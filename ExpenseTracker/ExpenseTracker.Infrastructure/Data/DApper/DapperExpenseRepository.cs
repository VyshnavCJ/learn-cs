using System.Data.Common;
using Dapper;
using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace ExpenseTracker.Infrastructure.Data.Dapper;

public sealed class DapperExpenseRepository : IExpenseRepository
{
    private readonly Func<DbConnection> _createConnection;
    private readonly string _tableName;
    private readonly string _schemaResourceName;
    private readonly string _insertSql;

    public DapperExpenseRepository(
        IOptions<ConnectionStringsOptions> connectionStrings,
        IOptions<DataAccess> dataAccess
    )
    {
        ArgumentNullException.ThrowIfNull(connectionStrings);
        ArgumentNullException.ThrowIfNull(dataAccess);

        var database = dataAccess.Value.DataBase;
        if (string.Equals(database, "SQLite", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = connectionStrings.Value.SQLite;
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _createConnection = () => new SqliteConnection(connectionString);
            _tableName = "Expenses";
            _schemaResourceName = "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.sql";
            _insertSql =
                "INSERT INTO Expenses " +
                "(Description, Amount, Category, Currency, ExpenseDate, CreatedAt) " +
                "VALUES (@Description, @Amount, @Category, @Currency, @ExpenseDate, @CreatedAt) " +
                "RETURNING Id";
        }
        else if (string.Equals(database, "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = connectionStrings.Value.SqlServer;
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _createConnection = () => new SqlConnection(connectionString);
            _tableName = "dbo.Expenses";
            _schemaResourceName =
                "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.SqlServer.sql";
            _insertSql =
                "INSERT INTO dbo.Expenses " +
                "(Description, Amount, Category, Currency, ExpenseDate, CreatedAt) " +
                "OUTPUT INSERTED.Id " +
                "VALUES (@Description, @Amount, @Category, @Currency, @ExpenseDate, @CreatedAt)";
        }
        else
        {
            throw new NotSupportedException($"Dapper does not support database '{database}'.");
        }

        InitializeDatabase();
    }

    public async Task<int> AddExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        await using var connection = _createConnection();
        await connection.OpenAsync();
        return await connection.ExecuteScalarAsync<int>(_insertSql, new
        {
            expense.Description,
            expense.Amount,
            Category = expense.Category.ToString(),
            expense.Currency,
            expense.ExpenseDate,
            expense.CreatedAt,
        });
    }

    public async Task<bool> DeleteExpense(int id)
    {
        await using var connection = _createConnection();
        await connection.OpenAsync();
        return await connection.ExecuteAsync(
            $"DELETE FROM {_tableName} WHERE Id = @Id",
            new { Id = id }
        ) > 0;
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        await using var connection = _createConnection();
        await connection.OpenAsync();
        var rows = await connection.QueryAsync<ExpenseRow>(
            $"SELECT Id, Description, Amount, Category, Currency, ExpenseDate, CreatedAt, UpdatedAt " +
            $"FROM {_tableName} ORDER BY Id"
        );

        return rows.Select(ToExpense).ToList();
    }

    public async Task<Expense?> GetByIdAsync(int id)
    {
        await using var connection = _createConnection();
        await connection.OpenAsync();
        var row = await connection.QuerySingleOrDefaultAsync<ExpenseRow>(
            $"SELECT Id, Description, Amount, Category, Currency, ExpenseDate, CreatedAt, UpdatedAt " +
            $"FROM {_tableName} WHERE Id = @Id",
            new { Id = id }
        );

        return row is null ? null : ToExpense(row);
    }

    public async Task<bool> UpdateExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        var updatedAt = expense.UpdatedAt ?? DateTime.UtcNow;
        await using var connection = _createConnection();
        await connection.OpenAsync();
        return await connection.ExecuteAsync(
            $"UPDATE {_tableName} SET Description = @Description, Amount = @Amount, " +
            "Category = @Category, Currency = @Currency, ExpenseDate = @ExpenseDate, " +
            "UpdatedAt = @UpdatedAt WHERE Id = @Id",
            new
            {
                expense.Description,
                expense.Amount,
                Category = expense.Category.ToString(),
                expense.Currency,
                expense.ExpenseDate,
                UpdatedAt = updatedAt,
                expense.Id,
            }
        ) > 0;
    }

    private void InitializeDatabase()
    {
        using var connection = _createConnection();
        connection.Open();

        using var schemaStream =
            typeof(DapperExpenseRepository).Assembly.GetManifestResourceStream(_schemaResourceName)
            ?? throw new InvalidOperationException(
                $"Embedded database schema '{_schemaResourceName}' was not found."
            );
        using var schemaReader = new StreamReader(schemaStream);
        using var command = connection.CreateCommand();
        command.CommandText = schemaReader.ReadToEnd();
        command.ExecuteNonQuery();
    }

    private static Expense ToExpense(ExpenseRow row)
    {
        return new Expense
        {
            Id = row.Id,
            Description = row.Description,
            Amount = row.Amount,
            Category = Enum.Parse<ExpenseCategory>(row.Category, ignoreCase: true),
            Currency = row.Currency,
            ExpenseDate = row.ExpenseDate,
            CreatedAt = row.CreatedAt,
            UpdatedAt = row.UpdatedAt,
        };
    }

    private sealed class ExpenseRow
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public DateTime ExpenseDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
