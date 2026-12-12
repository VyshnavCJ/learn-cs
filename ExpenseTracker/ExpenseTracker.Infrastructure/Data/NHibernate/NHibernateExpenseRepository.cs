using System.Data.Common;
using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Configuration;
using ExpenseTracker.Infrastructure.Data.NHibernate.Mappings;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Linq;

namespace ExpenseTracker.Infrastructure.Data.NHibernate;

public sealed class NHibernateExpenseRepository : IExpenseRepository, IDisposable
{
    private readonly ISessionFactory _sessionFactory;

    public NHibernateExpenseRepository(
        IOptions<ConnectionStringsOptions> connectionStrings,
        IOptions<DataAccess> dataAccess
    )
    {
        ArgumentNullException.ThrowIfNull(connectionStrings);
        ArgumentNullException.ThrowIfNull(dataAccess);

        var (connectionString, schemaResourceName, tableSchema, dialect, driver, createConnection) =
            GetDatabaseSettings(connectionStrings.Value, dataAccess.Value.DataBase);

        var configuration = new global::NHibernate.Cfg.Configuration();
        configuration.DataBaseIntegration(database =>
        {
            database.ConnectionString = connectionString;
        });
        configuration.SetProperty(global::NHibernate.Cfg.Environment.Dialect, dialect);
        configuration.SetProperty(global::NHibernate.Cfg.Environment.ConnectionDriver, driver);
        configuration.AddMapping(ExpenseMapping.Create(tableSchema));
        InitializeDatabase(createConnection, schemaResourceName);
        _sessionFactory = configuration.BuildSessionFactory();
    }

    public async Task<int> AddExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();
        await session.SaveAsync(expense);
        await transaction.CommitAsync();
        return expense.Id;
    }

    public async Task<bool> DeleteExpense(int id)
    {
        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();
        var expense = await session.GetAsync<Expense>(id);
        if (expense is null)
        {
            await transaction.RollbackAsync();
            return false;
        }

        await session.DeleteAsync(expense);
        await transaction.CommitAsync();
        return true;
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        using var session = _sessionFactory.OpenSession();
        return await session.Query<Expense>().OrderBy(expense => expense.Id).ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int id)
    {
        using var session = _sessionFactory.OpenSession();
        return await session.GetAsync<Expense>(id);
    }

    public async Task<bool> UpdateExpense(Expense expense)
    {
        ArgumentNullException.ThrowIfNull(expense);

        using var session = _sessionFactory.OpenSession();
        using var transaction = session.BeginTransaction();
        var storedExpense = await session.GetAsync<Expense>(expense.Id);
        if (storedExpense is null)
        {
            await transaction.RollbackAsync();
            return false;
        }

        storedExpense.Description = expense.Description;
        storedExpense.Amount = expense.Amount;
        storedExpense.Category = expense.Category;
        storedExpense.Currency = expense.Currency;
        storedExpense.ExpenseDate = expense.ExpenseDate;
        storedExpense.UpdatedAt = expense.UpdatedAt ?? DateTime.UtcNow;

        await transaction.CommitAsync();
        return true;
    }

    public void Dispose()
    {
        _sessionFactory.Dispose();
    }

    private static (
        string ConnectionString,
        string SchemaResourceName,
        string? TableSchema,
        string Dialect,
        string Driver,
        Func<DbConnection> CreateConnection
    ) GetDatabaseSettings(ConnectionStringsOptions connectionStrings, string database)
    {
        if (string.Equals(database, "SQLite", StringComparison.OrdinalIgnoreCase))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.SQLite);
            return (
                connectionStrings.SQLite,
                "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.sql",
                null,
                "NHibernate.Extensions.Sqlite.SqliteDialect, NHibernate.Extensions.Sqlite",
                "NHibernate.Extensions.Sqlite.SqliteDriver, NHibernate.Extensions.Sqlite",
                () => new SqliteConnection(connectionStrings.SQLite)
            );
        }

        if (string.Equals(database, "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.SqlServer);
            return (
                connectionStrings.SqlServer,
                "ExpenseTracker.Infrastructure.Data.Scripts.CreateExpenseTable.SqlServer.sql",
                "dbo",
                typeof(MsSql2012Dialect).AssemblyQualifiedName!,
                typeof(MicrosoftDataSqlClientDriver).AssemblyQualifiedName!,
                () => new SqlConnection(connectionStrings.SqlServer)
            );
        }

        throw new NotSupportedException($"NHibernate does not support database '{database}'.");
    }

    private static void InitializeDatabase(
        Func<DbConnection> createConnection,
        string schemaResourceName
    )
    {
        using var connection = createConnection();
        connection.Open();

        using var schemaStream =
            typeof(NHibernateExpenseRepository).Assembly.GetManifestResourceStream(
                schemaResourceName
            )
            ?? throw new InvalidOperationException(
                $"Embedded database schema '{schemaResourceName}' was not found."
            );
        using var schemaReader = new StreamReader(schemaStream);
        using var command = connection.CreateCommand();
        command.CommandText = schemaReader.ReadToEnd();
        command.ExecuteNonQuery();
    }
}
