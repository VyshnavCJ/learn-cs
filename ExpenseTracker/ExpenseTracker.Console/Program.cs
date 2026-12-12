using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Application.Services;
using ExpenseTracker.ConsoleApp;
using ExpenseTracker.Infrastructure.Configuration;
using ExpenseTracker.Infrastructure.Data.ADO.NET;
using ExpenseTracker.Infrastructure.Data.ADO.NET.SqlServer;
using ExpenseTracker.Infrastructure.Data.Dapper;
using ExpenseTracker.Infrastructure.Data.EFCore;
using ExpenseTracker.Infrastructure.Data.NHibernate;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

IHost? host = null;

try
{
    var builder = Host.CreateApplicationBuilder(args);

    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    var provider = builder.Configuration["DataAccess:Provider"];
    var database = builder.Configuration["DataAccess:Database"];
    Console.WriteLine($"Provider: {provider}");
    Console.WriteLine($"Database: {database}");

    builder.Services.Configure<DataAccess>(builder.Configuration.GetSection("DataAccess"));
    builder.Services.Configure<ConnectionStringsOptions>(
        builder.Configuration.GetSection("ConnectionStrings")
    );

    builder.Services.AddKeyedSingleton<IExpenseRepository, AdoNetExpenseRepository>(
        "ADO.NET:SQLITE"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, AdoNetSqlServerExpenseRepository>(
        "ADO.NET:SQLSERVER"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, DapperExpenseRepository>(
        "DAPPER:SQLITE"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, DapperExpenseRepository>(
        "DAPPER:SQLSERVER"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, NHibernateExpenseRepository>(
        "NHIBERNATE:SQLITE"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, NHibernateExpenseRepository>(
        "NHIBERNATE:SQLSERVER"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, EFCoreExpenseRepository>(
        "EFCORE:SQLITE"
    );
    builder.Services.AddKeyedSingleton<IExpenseRepository, EFCoreExpenseRepository>(
        "EFCORE:SQLSERVER"
    );
    builder.Services.AddSingleton<IExpenseRepository>(serviceProvider =>
        serviceProvider.GetRequiredKeyedService<IExpenseRepository>(
            $"{provider}:{database}".ToUpperInvariant()
        )
    );
    builder.Services.AddSingleton<IExpenseService, ExpenseService>();
    builder.Services.AddSingleton(serviceProvider => new ExpenseConsoleMenu(
        serviceProvider.GetRequiredService<IExpenseService>(),
        Console.In,
        Console.Out
    ));

    host = builder.Build();
    await host.StartAsync();
    await host.Services.GetRequiredService<ExpenseConsoleMenu>().RunAsync();
    await host.StopAsync();
}
catch (Exception exception)
{
    var logger = host?.Services.GetService<ILoggerFactory>()?.CreateLogger("ExpenseTracker");
    GlobalExceptionHandler.Handle(exception, logger);
}
finally
{
    host?.Dispose();
}
