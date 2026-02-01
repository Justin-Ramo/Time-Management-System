using MySql.Data.MySqlClient;
using System.Data;

namespace TimeManagementSystem.Services
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseHelper> _logger;

        public DatabaseHelper(IConfiguration configuration, ILogger<DatabaseHelper> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException(nameof(configuration), "Connection string not found");
            _logger = logger;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<DataTable> ExecuteQueryAsync(string query, MySqlParameter[]? parameters = null)
        {
            DataTable dataTable = new DataTable();
            
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection opened successfully.");
                    
                    using (var command = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);
                        
                        using (var adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                            _logger.LogInformation("Query executed successfully. Rows returned: {RowCount}", dataTable.Rows.Count);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing query: {Query}", query);
                throw;
            }
            
            return dataTable;
        }

        public async Task<int> ExecuteNonQueryAsync(string query, MySqlParameter[]? parameters = null)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection opened successfully for non-query.");
                    
                    using (var command = new MySqlCommand(query, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);
                        
                        int result = await command.ExecuteNonQueryAsync();
                        _logger.LogInformation("Non-query executed successfully. Rows affected: {RowsAffected}", result);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing non-query: {Query}", query);
                throw;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection test successful.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database connection test failed.");
                return false;
            }
        }

        // Keep synchronous versions for compatibility
        public DataTable ExecuteQuery(string query, MySqlParameter[]? parameters = null)
        {
            return ExecuteQueryAsync(query, parameters).GetAwaiter().GetResult();
        }

        public int ExecuteNonQuery(string query, MySqlParameter[]? parameters = null)
        {
            return ExecuteNonQueryAsync(query, parameters).GetAwaiter().GetResult();
        }

        public bool TestConnection()
        {
            return TestConnectionAsync().GetAwaiter().GetResult();
        }
    }
}