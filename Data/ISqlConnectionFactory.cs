using System.Data;

namespace ProductInventory.Data;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
