using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace EmployeeApi.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, ILogger logger)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        await EnsureDatabaseExistsAsync(connectionString, logger);

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("Ensured Employees table schema exists.");

        await SeedEmployeesAsync(context, logger);
    }

    private static async Task EnsureDatabaseExistsAsync(string connectionString, ILogger logger)
    {
        var builder = new MySqlConnectionStringBuilder(connectionString);
        var databaseName = builder.Database;

        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException("Connection string must include a Database name.");

        builder.Database = string.Empty;

        await using var connection = new MySqlConnection(builder.ConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText =
            $"CREATE DATABASE IF NOT EXISTS `{databaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
        await command.ExecuteNonQueryAsync();

        logger.LogInformation("Ensured database '{DatabaseName}' exists.", databaseName);
    }

    private static async Task SeedEmployeesAsync(AppDbContext context, ILogger logger)
    {
        if (await context.Employees.AnyAsync())
        {
            logger.LogInformation("Employees table already contains data; skipping seed.");
            return;
        }

        context.Employees.AddRange(
            new Employee
            {
                Name = "Rahul Sharma",
                City = "Pune",
                State = "Maharashtra",
                Country = "India",
                EmailId = "rahul.sharma@email.com",
                PhoneNo = "9876543210"
            },
            new Employee
            {
                Name = "Priya Patel",
                City = "Ahmedabad",
                State = "Gujarat",
                Country = "India",
                EmailId = "priya.patel@email.com",
                PhoneNo = "9123456780"
            },
            new Employee
            {
                Name = "Amit Kumar",
                City = "Pune",
                State = "Maharashtra",
                Country = "India",
                EmailId = "amit.kumar@email.com",
                PhoneNo = "9988776655"
            },
            new Employee
            {
                Name = "John Smith",
                City = "NewYork",
                State = "NewYork",
                Country = "USA",
                EmailId = "john.smith@email.com",
                PhoneNo = "1234567890"
            },
            new Employee
            {
                Name = "Emily Davis",
                City = "LosAngeles",
                State = "California",
                Country = "USA",
                EmailId = "emily.davis@email.com",
                PhoneNo = "2345678901"
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} employees.", await context.Employees.CountAsync());
    }
}
