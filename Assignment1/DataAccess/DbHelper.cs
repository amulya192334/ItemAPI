using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace Assignment1.DataAccess
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            try
            {
                _connectionString = configuration.GetConnectionString("DefaultConnection");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting connection string: {ex.Message}");
            }
        }

        public SqlConnection GetConnection()
        {
            try
            {
                return new SqlConnection(_connectionString);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating connection: {ex.Message}");
            }
        }
    }
}