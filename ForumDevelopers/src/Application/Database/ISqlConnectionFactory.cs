using System.Data;

namespace Application.Database;

public interface ISqlConnectionFactory
{
    IDbConnection Create();
}