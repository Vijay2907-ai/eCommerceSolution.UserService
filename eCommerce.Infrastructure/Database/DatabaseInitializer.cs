using Dapper;
using eCommerce.Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace eCommerce.Infrastructure.Database
{
    public class DatabaseInitializer
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(IDbConnectionFactory connectionFactory, ILogger<DatabaseInitializer> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection();

                const string createTableSql = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                    BEGIN
                        CREATE TABLE Users
                        (
                            UserId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                            PersonName NVARCHAR(100) NOT NULL,
                            Gender NVARCHAR(20) NOT NULL,
                            Email NVARCHAR(100) UNIQUE NOT NULL,
                            Password NVARCHAR(255) NOT NULL,
                            CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
                            UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
                        );
                    END";

                const string createIndexSql = @"
                    IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Email')
                    BEGIN
                        CREATE INDEX IX_Users_Email ON Users(Email);
                    END";

                await connection.ExecuteAsync(createTableSql);
                await connection.ExecuteAsync(createIndexSql);

                _logger.LogInformation("Database initialized successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the database.");
                throw;
            }
        }
    }
}
