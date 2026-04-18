using eCommerce.Core.DTO;
using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.Repository;
using eCommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure.Repositories
{
    internal class UserRespository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRespository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<ApplicationUser?> AddUser(ApplicationUser user)
        {
            const string sql = @"
                INSERT INTO Users (UserId, PersonName, Gender, Email, Password, CreatedAt, UpdatedAt)
                VALUES (@UserId, @PersonName, @Gender, @Email, @Password, @CreatedAt, @UpdatedAt);

                SELECT UserId, PersonName, Gender, Email, Password 
                FROM Users 
                WHERE UserId = @UserId;";

            user.UserId = Guid.NewGuid();

            using var connection = _connectionFactory.CreateConnection();

            var result = await connection.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new
            {
                user.UserId,
                user.PersonName,
                user.Gender,
                user.Email,
                user.Password,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            return result;
        }

        public async Task<ApplicationUser?> GetUserByEmailandPassword(string? email, string? password)
        {
            const string sql = @"
                SELECT UserId, PersonName, Gender, Email, Password 
                FROM Users 
                WHERE Email = @Email AND Password = @Password;";

            using var connection = _connectionFactory.CreateConnection();

            var user = await connection.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new
            {
                Email = email,
                Password = password
            });

            return user;
        }

        public async Task<bool> EmailExistsAsync(string? email)
        {
            const string sql = @"
                SELECT COUNT(1) 
                FROM Users 
                WHERE Email = @Email;";

            using var connection = _connectionFactory.CreateConnection();

            var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });

            return count > 0;
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string? email)
        {
            const string sql = @"
                SELECT UserId, PersonName, Gender, Email, Password 
                FROM Users 
                WHERE Email = @Email;";

            using var connection = _connectionFactory.CreateConnection();

            var user = await connection.QuerySingleOrDefaultAsync<ApplicationUser>(sql, new { Email = email });

            return user;
        }
    }
}
