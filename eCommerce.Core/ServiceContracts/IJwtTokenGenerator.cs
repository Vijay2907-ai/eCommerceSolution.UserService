using eCommerce.Core.Entities;

namespace eCommerce.Core.ServiceContracts
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser user);
    }
}
