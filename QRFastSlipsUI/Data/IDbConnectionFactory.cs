using System.Data;
using Microsoft.Data.SqlClient;

namespace QRFastSlipsUI.Data;
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' bulunamadı.");
    }
    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}