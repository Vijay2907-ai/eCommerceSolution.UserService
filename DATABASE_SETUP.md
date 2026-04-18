# Dapper Database Configuration Guide

## Overview
This eCommerce User Service application uses **Dapper** as the micro-ORM for database access, connecting to **SQL Server**.

## Prerequisites
- .NET 8 SDK
- SQL Server 2019+ or SQL Server LocalDB
- SQL Server Management Studio (SSMS) or Azure Data Studio (optional)

## Database Configuration

### Connection Strings

#### Development Environment (LocalDB)
Located in `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=eCommerceUserDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

#### Production Environment
Located in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=eCommerceUserDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
  }
}
```

**Important**: Update the password and server details for your production environment.

## Database Schema

### Users Table
The application automatically creates the following table on startup:

```sql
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

CREATE INDEX IX_Users_Email ON Users(Email);
```

## How It Works

### 1. Database Connection Factory
- **Interface**: `IDbConnectionFactory`
- **Implementation**: `SqlConnectionFactory`
- Creates SQL connections using the connection string from configuration

### 2. Repository Pattern with Dapper
- **UserRepository** uses Dapper for all database operations
- Raw SQL queries with parameterized inputs to prevent SQL injection
- Async/await pattern for all database calls

### 3. Automatic Database Initialization
- `DatabaseInitializer` runs on application startup
- Creates tables if they don't exist
- Creates indexes for performance optimization

## Package Dependencies

- **Dapper** (v2.1.35) - Micro-ORM for SQL queries
- **Microsoft.Data.SqlClient** (v5.2.0) - SQL Server data provider
- **Microsoft.Extensions.Configuration.Abstractions** (v8.0.0) - Configuration support

## Running the Application

1. **Using LocalDB (Development)**:
   ```bash
   dotnet run --project eCommerce.API
   ```
   The database will be created automatically.

2. **Using SQL Server**:
   - Ensure SQL Server is running
   - Update connection string in `appsettings.json`
   - Run the application

## Manual Database Setup (Optional)

If you prefer to create the database manually, run the SQL script:
```bash
sqlcmd -S (localdb)\mssqllocaldb -i eCommerce.Infrastructure/Database/Scripts/CreateUsersTable.sql
```

## Dapper Usage Examples

### Insert Operation
```csharp
const string sql = @"
    INSERT INTO Users (UserId, PersonName, Gender, Email, Password, CreatedAt, UpdatedAt)
    VALUES (@UserId, @PersonName, @Gender, @Email, @Password, @CreatedAt, @UpdatedAt);";

await connection.ExecuteAsync(sql, new { ... });
```

### Query Operation
```csharp
const string sql = @"
    SELECT UserId, PersonName, Gender, Email, Password 
    FROM Users 
    WHERE Email = @Email AND Password = @Password;";

var user = await connection.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new { Email = email });
```

## Security Considerations

?? **Important Security Notes**:
1. **Passwords**: Currently stored in plain text. Implement password hashing (e.g., BCrypt, ASP.NET Core Identity)
2. **Connection Strings**: Store sensitive connection strings in User Secrets or Azure Key Vault
3. **SQL Injection**: Dapper uses parameterized queries by default, which prevents SQL injection
4. **JWT Tokens**: Currently hardcoded - implement proper JWT generation

## Troubleshooting

### Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure database permissions are correct

### LocalDB Issues
```bash
# Check if LocalDB is installed
sqllocaldb info

# Create LocalDB instance if needed
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

## Architecture

```
eCommerce.API
??? Program.cs (Database initialization)
??? appsettings.json (Connection strings)

eCommerce.Infrastructure
??? Data/
?   ??? IDbConnectionFactory.cs
?   ??? SqlConnectionFactory.cs
??? Database/
?   ??? DatabaseInitializer.cs
?   ??? Scripts/CreateUsersTable.sql
??? Repositories/
    ??? UserRepository.cs (Dapper queries)
```

## Next Steps

1. Implement password hashing
2. Add data validation
3. Implement proper error handling
4. Add logging for database operations
5. Consider adding migrations support (e.g., FluentMigrator, DbUp)
6. Implement JWT token generation
