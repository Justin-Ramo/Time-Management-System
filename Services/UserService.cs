using MySql.Data.MySqlClient;
using TimeManagementSystem.Models;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace TimeManagementSystem.Services
{
    public class UserService
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly ILogger<UserService> _logger;

        public UserService(DatabaseHelper dbHelper, ILogger<UserService> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public User? Login(string username, string password)
        {
            try
            {
                _logger.LogInformation($"Attempting login for user: {username}");
                
                // Hash the password for comparison
                string hashedPassword = HashPassword(password);
                
                string query = "SELECT * FROM users WHERE username = @username AND password = @password";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@username", username),
                    new MySqlParameter("@password", hashedPassword)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                if (result.Rows.Count > 0)
                {
                    var row = result.Rows[0];
                    _logger.LogInformation($"Login successful for user: {username}");
                    return new User
                    {
                        Id = Convert.ToInt32(row["id"]),
                        Username = row["username"].ToString() ?? "",
                        Email = row["email"].ToString() ?? "",
                        Role = row["role"].ToString() ?? "user",
                        CreatedAt = Convert.ToDateTime(row["created_at"])
                    };
                }
                _logger.LogWarning($"Login failed for user: {username}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during login for user: {username}");
                return null;
            }
        }

        public bool Register(User user)
        {
            try
            {
                _logger.LogInformation($"Attempting to register user: {user.Username}");
                
                // Debug: Log the incoming user data
                _logger.LogInformation($"Registration data - Username: '{user.Username}', Email: '{user.Email}', Password length: {user.Password?.Length}");
                
                // Validate required fields
                if (string.IsNullOrWhiteSpace(user.Username) || 
                    string.IsNullOrWhiteSpace(user.Password) || 
                    string.IsNullOrWhiteSpace(user.Email))
                {
                    _logger.LogWarning("Registration failed - missing required fields");
                    _logger.LogWarning($"Username empty: {string.IsNullOrWhiteSpace(user.Username)}, Email empty: {string.IsNullOrWhiteSpace(user.Email)}, Password empty: {string.IsNullOrWhiteSpace(user.Password)}");
                    return false;
                }

                // First check if username or email already exists
                string checkQuery = "SELECT COUNT(*) FROM users WHERE username = @username OR email = @email";
                var checkParameters = new MySqlParameter[]
                {
                    new MySqlParameter("@username", user.Username),
                    new MySqlParameter("@email", user.Email)
                };

                var checkResult = _dbHelper.ExecuteQuery(checkQuery, checkParameters);
                int existingCount = Convert.ToInt32(checkResult.Rows[0][0]);
                
                if (existingCount > 0)
                {
                    _logger.LogWarning($"Registration failed - user already exists: {user.Username}");
                    return false;
                }

                // Hash the password before storing
                string hashedPassword = HashPassword(user.Password);
                _logger.LogInformation($"Password hashed successfully. Hash: {hashedPassword}");

                // Insert new user with hashed password
                string query = @"INSERT INTO users (username, password, email, role, created_at) 
                            VALUES (@username, @password, @email, @role, NOW())";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@username", user.Username.Trim()),
                    new MySqlParameter("@password", hashedPassword),
                    new MySqlParameter("@email", user.Email.Trim()),
                    new MySqlParameter("@role", user.Role ?? "user")
                };

                int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
                bool success = rowsAffected > 0;
                
                if (success)
                {
                    _logger.LogInformation($"User registered successfully: {user.Username}");
                    _logger.LogInformation($"Rows affected: {rowsAffected}");
                }
                else
                {
                    _logger.LogWarning($"User registration failed: {user.Username}");
                    _logger.LogWarning($"Rows affected: {rowsAffected}");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during registration for user: {user.Username}");
                return false;
            }
        }

        // Add password hashing method
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public List<User> GetAllUsers()
{
    try
    {
        // Remove project-related statistics from the query
        string query = @"SELECT u.*, 
                       (SELECT COUNT(*) FROM tasks t WHERE t.user_id = u.id) as task_count,
                       (SELECT COUNT(*) FROM time_entries te WHERE te.user_id = u.id) as time_entry_count,
                       (SELECT COALESCE(SUM(duration), 0) FROM time_entries te WHERE te.user_id = u.id) as total_hours
                       FROM users u
                       ORDER BY u.created_at DESC";
        var result = _dbHelper.ExecuteQuery(query);
        
        var users = new List<User>();
        foreach (DataRow row in result.Rows)
        {
            users.Add(new User
            {
                Id = Convert.ToInt32(row["id"]),
                Username = row["username"].ToString() ?? "",
                Email = row["email"].ToString() ?? "",
                Role = row["role"].ToString() ?? "user",
                CreatedAt = Convert.ToDateTime(row["created_at"]),
                TaskCount = Convert.ToInt32(row["task_count"]),
                TimeEntryCount = Convert.ToInt32(row["time_entry_count"]),
                TotalHours = Convert.ToDecimal(row["total_hours"])
            });
        }
        _logger.LogInformation($"Retrieved {users.Count} users from database");
        return users;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all users");
        return new List<User>();
    }
}

        public User? GetUserById(int userId)
        {
            try
            {
                string query = @"SELECT u.*, 
                               (SELECT COUNT(*) FROM tasks t WHERE t.user_id = u.id) as task_count,
                               (SELECT COUNT(*) FROM time_entries te WHERE te.user_id = u.id) as time_entry_count,
                               (SELECT COALESCE(SUM(duration), 0) FROM time_entries te WHERE te.user_id = u.id) as total_hours
                               FROM users u
                               WHERE u.id = @id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@id", userId)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                if (result.Rows.Count > 0)
                {
                    var row = result.Rows[0];
                    return new User
                    {
                        Id = Convert.ToInt32(row["id"]),
                        Username = row["username"].ToString() ?? "",
                        Email = row["email"].ToString() ?? "",
                        Role = row["role"].ToString() ?? "user",
                        CreatedAt = Convert.ToDateTime(row["created_at"]),
                        TaskCount = Convert.ToInt32(row["task_count"]),
                        TimeEntryCount = Convert.ToInt32(row["time_entry_count"]),
                        TotalHours = Convert.ToDecimal(row["total_hours"])
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user by ID: {userId}");
                return null;
            }
        }

        public bool UpdateUser(User user)
        {
            try
            {
                string query = @"UPDATE users 
                               SET username = @username, email = @email, role = @role 
                               WHERE id = @id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@username", user.Username),
                    new MySqlParameter("@email", user.Email),
                    new MySqlParameter("@role", user.Role),
                    new MySqlParameter("@id", user.Id)
                };

                bool success = _dbHelper.ExecuteNonQuery(query, parameters) > 0;
                if (success)
                {
                    _logger.LogInformation($"User updated successfully: {user.Username}");
                }
                else
                {
                    _logger.LogWarning($"User update failed: {user.Username}");
                }
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating user: {user.Username}");
                return false;
            }
        }

        public bool UpdateUserPassword(int userId, string newPassword)
        {
            try
            {
                string hashedPassword = HashPassword(newPassword);
                string query = "UPDATE users SET password = @password WHERE id = @id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@password", hashedPassword),
                    new MySqlParameter("@id", userId)
                };

                bool success = _dbHelper.ExecuteNonQuery(query, parameters) > 0;
                if (success)
                {
                    _logger.LogInformation($"Password updated for user ID: {userId}");
                }
                else
                {
                    _logger.LogWarning($"Password update failed for user ID: {userId}");
                }
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating password for user ID: {userId}");
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                // First, delete related records to maintain referential integrity
                var deleteQueries = new[]
                {
                    "DELETE FROM time_entries WHERE user_id = @id",
                    "DELETE FROM tasks WHERE user_id = @id",
                    "DELETE FROM users WHERE id = @id"
                };

                foreach (string query in deleteQueries)
                {
                    var parameters = new MySqlParameter[]
                    {
                        new MySqlParameter("@id", userId)
                    };
                    _dbHelper.ExecuteNonQuery(query, parameters);
                }

                _logger.LogInformation($"User deleted successfully: {userId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting user: {userId}");
                return false;
            }
        }

        public bool IsUsernameAvailable(string username, int? excludeUserId = null)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM users WHERE username = @username";
                var parameters = new List<MySqlParameter>
                {
                    new MySqlParameter("@username", username)
                };

                if (excludeUserId.HasValue)
                {
                    query += " AND id != @excludeId";
                    parameters.Add(new MySqlParameter("@excludeId", excludeUserId.Value));
                }

                var result = _dbHelper.ExecuteQuery(query, parameters.ToArray());
                return Convert.ToInt32(result.Rows[0][0]) == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking username availability: {username}");
                return false;
            }
        }

        public bool IsEmailAvailable(string email, int? excludeUserId = null)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM users WHERE email = @email";
                var parameters = new List<MySqlParameter>
                {
                    new MySqlParameter("@email", email)
                };

                if (excludeUserId.HasValue)
                {
                    query += " AND id != @excludeId";
                    parameters.Add(new MySqlParameter("@excludeId", excludeUserId.Value));
                }

                var result = _dbHelper.ExecuteQuery(query, parameters.ToArray());
                return Convert.ToInt32(result.Rows[0][0]) == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking email availability: {email}");
                return false;
            }
        }
    }
}