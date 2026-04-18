using System.Data;

using System.Data;

namespace eCommerce.Infrastructure.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
