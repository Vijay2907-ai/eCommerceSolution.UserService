using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Repository
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> AddUser(ApplicationUser user);
        Task<ApplicationUser?> GetUserByEmailandPassword(string? email, string? password);
        Task<bool> EmailExistsAsync(string? email);
        Task<ApplicationUser?> GetUserByEmailAsync(string? email);
    }
}
