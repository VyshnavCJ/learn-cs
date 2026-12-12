using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Infrastructure.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ExpenseTracker.Infrastructure.Data.ADO.NET.SqlServer;

public class AdoNetSqlServerExpenseRepository : IExpenseRepository
{
    private const string SchemaResourceName =
        "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.SqlServer.sql";
    private readonly string _connectionString;

    public AdoNetSqlServerExpenseRepository(IOptions<ConnectionStringsOptions> connectionStrings)
    {
        ArgumentNullException.ThrowIfNull(connectionStrings);
        _connectionString = connectionStrings.Value.SqlServer;
        ArgumentException.ThrowIfNullOrWhiteSpace(_connectionString);
        InitializeDatabase(_connectionString);
    }

    async Task<int> IExpenseRepository.AddExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "INSERT INTO dbo.Expenses " +
            "(Description, Amount, Category, Currency, ExpenseDate, CreatedAt) " +
            "OUTPUT INSERTED.Id " +
            "VALUES (@Description, @Amount, @Category, @Currency, @ExpenseDate, @CreatedAt)",
            connection
        );
        command.Parameters.AddWithValue("@Description", expense.Description);
        command.Parameters.AddWithValue("@Amount", expense.Amount);
        command.Parameters.AddWithValue("@Category", expense.Category.ToString());
        command.Parameters.AddWithValue("@Currency", expense.Currency);
        command.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
        command.Parameters.AddWithValue("@CreatedAt", expense.CreatedAt);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    async Task<bool> IExpenseRepository.DeleteExpense(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "DELETE FROM dbo.Expenses WHERE Id = @Id",
            connection
        );
        command.Parameters.AddWithValue("@Id", id);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    async Task<IEnumerable<Expense>> IExpenseRepository.GetAllAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "SELECT Id, Description, Amount, Category, Currency, ExpenseDate, CreatedAt, UpdatedAt " +
            "FROM dbo.Expenses ORDER BY Id",
            connection
        );
        await using var reader = await command.ExecuteReaderAsync();
        var expenses = new List<Expense>();

        while (await reader.ReadAsync())
        {
            expenses.Add(ReadExpense(reader));
        }

        return expenses;
    }

    async Task<Expense?> IExpenseRepository.GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "SELECT Id, Description, Amount, Category, Currency, ExpenseDate, CreatedAt, UpdatedAt " +
            "FROM dbo.Expenses WHERE Id = @Id",
            connection
        );
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadExpense(reader) : null;
    }

    async Task<bool> IExpenseRepository.UpdateExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        var updatedAt = expense.UpdatedAt ?? DateTime.UtcNow;
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "UPDATE dbo.Expenses SET Description = @Description, Amount = @Amount, " +
            "Category = @Category, Currency = @Currency, ExpenseDate = @ExpenseDate, " +
            "UpdatedAt = @UpdatedAt WHERE Id = @Id",
            connection
        );
        command.Parameters.AddWithValue("@Description", expense.Description);
        command.Parameters.AddWithValue("@Amount", expense.Amount);
        command.Parameters.AddWithValue("@Category", expense.Category.ToString());
        command.Parameters.AddWithValue("@Currency", expense.Currency);
        command.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
        command.Parameters.AddWithValue("@UpdatedAt", updatedAt);
        command.Parameters.AddWithValue("@Id", expense.Id);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static Expense ReadExpense(SqlDataReader reader)
    {
        return new Expense
        {
            Id = reader.GetInt32(0),
            Description = reader.GetString(1),
            Amount = reader.GetDecimal(2),
            Category = Enum.Parse<ExpenseCategory>(reader.GetString(3), ignoreCase: true),
            Currency = reader.GetString(4),
            ExpenseDate = reader.GetDateTime(5),
            CreatedAt = reader.GetDateTime(6),
            UpdatedAt = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
        };
    }

    private static void InitializeDatabase(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using var schemaStream =
            typeof(AdoNetSqlServerExpenseRepository)
                .Assembly.GetManifestResourceStream(SchemaResourceName)
            ?? throw new InvalidOperationException(
                $"Embedded database schema '{SchemaResourceName}' was not found."
            );
        using var schemaReader = new StreamReader(schemaStream);
        var schema = schemaReader.ReadToEnd();

        using var command = connection.CreateCommand();
        command.CommandText = schema;
        command.ExecuteNonQuery();
    }
}
