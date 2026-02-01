using MySql.Data.MySqlClient;
using TimeManagementSystem.Models;
using System.Data;

namespace TimeManagementSystem.Services
{
    public class TaskService
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly ILogger<TaskService> _logger;

        public TaskService(DatabaseHelper dbHelper, ILogger<TaskService> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public bool CreateTask(ProjectTask task)
        {
            _logger.LogInformation("=== TASK SERVICE: CREATE TASK START ===");
            _logger.LogInformation($"Task Data Received:");
            _logger.LogInformation($"  Title: '{task.Title}'");
            _logger.LogInformation($"  UserId: {task.UserId}");
            _logger.LogInformation($"  DueDate: {task.DueDate}");
            _logger.LogInformation($"  Status: {task.Status}");
            _logger.LogInformation($"  Priority: {task.Priority}");
            _logger.LogInformation($"  EstimatedHours: {task.EstimatedHours}");
            _logger.LogInformation($"  ActualHours: {task.ActualHours}");
            
            try
            {
                // First, verify the user exists
                string verifyUserQuery = "SELECT COUNT(*) FROM users WHERE id = @user_id";
                var verifyParams = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", task.UserId)
                };
                
                var verifyResult = _dbHelper.ExecuteQuery(verifyUserQuery, verifyParams);
                int userCount = Convert.ToInt32(verifyResult.Rows[0][0]);
                
                if (userCount == 0)
                {
                    _logger.LogError($"User with ID {task.UserId} does not exist!");
                    return false;
                }

                // Create the INSERT query - removed created_at column
                string query = @"INSERT INTO tasks 
                                (user_id, title, description, status, priority, 
                                 estimated_hours, actual_hours, due_date) 
                                VALUES 
                                (@user_id, @title, @description, @status, @priority, 
                                 @estimated_hours, @actual_hours, @due_date)";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", task.UserId),
                    new MySqlParameter("@title", task.Title ?? ""),
                    new MySqlParameter("@description", task.Description ?? ""),
                    new MySqlParameter("@status", task.Status ?? "pending"),
                    new MySqlParameter("@priority", task.Priority ?? "medium"),
                    new MySqlParameter("@estimated_hours", task.EstimatedHours),
                    new MySqlParameter("@actual_hours", task.ActualHours),
                    new MySqlParameter("@due_date", task.DueDate.Date)
                };

                _logger.LogInformation($"Executing SQL query: {query}");
                _logger.LogInformation($"Parameters: UserId={task.UserId}, Title='{task.Title}', DueDate={task.DueDate.Date}");
                
                int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
                _logger.LogInformation($"Rows affected: {rowsAffected}");
                
                bool success = rowsAffected > 0;
                
                if (success)
                {
                    _logger.LogInformation("=== TASK CREATED SUCCESSFULLY ===");
                }
                else
                {
                    _logger.LogError("=== TASK CREATION FAILED - No rows affected ===");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"=== TASK CREATION ERROR ===");
                _logger.LogError($"Message: {ex.Message}");
                _logger.LogError($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner Exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        public bool UpdateTask(ProjectTask task)
        {
            _logger.LogInformation("=== TASK SERVICE: UPDATE TASK START ===");
            _logger.LogInformation($"Task ID: {task.Id}");
            _logger.LogInformation($"Task Data:");
            _logger.LogInformation($"  Title: '{task.Title}'");
            _logger.LogInformation($"  UserId: {task.UserId}");
            _logger.LogInformation($"  DueDate: {task.DueDate}");
            _logger.LogInformation($"  Status: {task.Status}");
            _logger.LogInformation($"  Priority: {task.Priority}");
            _logger.LogInformation($"  EstimatedHours: {task.EstimatedHours}");
            _logger.LogInformation($"  ActualHours: {task.ActualHours}");
            
            try
            {
                // First, verify the user exists
                string verifyUserQuery = "SELECT COUNT(*) FROM users WHERE id = @user_id";
                var verifyParams = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", task.UserId)
                };
                
                var verifyResult = _dbHelper.ExecuteQuery(verifyUserQuery, verifyParams);
                int userCount = Convert.ToInt32(verifyResult.Rows[0][0]);
                
                if (userCount == 0)
                {
                    _logger.LogError($"User with ID {task.UserId} does not exist!");
                    return false;
                }

                // Create the UPDATE query
                string query = @"UPDATE tasks 
                                SET user_id = @user_id, 
                                    title = @title, 
                                    description = @description, 
                                    status = @status, 
                                    priority = @priority, 
                                    estimated_hours = @estimated_hours, 
                                    actual_hours = @actual_hours, 
                                    due_date = @due_date
                                WHERE id = @id";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", task.UserId),
                    new MySqlParameter("@title", task.Title ?? ""),
                    new MySqlParameter("@description", task.Description ?? ""),
                    new MySqlParameter("@status", task.Status ?? "pending"),
                    new MySqlParameter("@priority", task.Priority ?? "medium"),
                    new MySqlParameter("@estimated_hours", task.EstimatedHours),
                    new MySqlParameter("@actual_hours", task.ActualHours),
                    new MySqlParameter("@due_date", task.DueDate.Date),
                    new MySqlParameter("@id", task.Id)
                };

                _logger.LogInformation($"Executing SQL query: {query}");
                _logger.LogInformation($"Parameters: TaskId={task.Id}, UserId={task.UserId}, Title='{task.Title}', DueDate={task.DueDate.Date}");
                
                int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
                _logger.LogInformation($"Rows affected: {rowsAffected}");
                
                bool success = rowsAffected > 0;
                
                if (success)
                {
                    _logger.LogInformation("=== TASK UPDATED SUCCESSFULLY ===");
                }
                else
                {
                    _logger.LogError("=== TASK UPDATE FAILED - No rows affected ===");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"=== TASK UPDATE ERROR ===");
                _logger.LogError($"Message: {ex.Message}");
                _logger.LogError($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner Exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        public bool UpdateTaskStatus(int taskId, string status)
        {
            string query = "UPDATE tasks SET status = @status WHERE id = @id";
            var parameters = new MySqlParameter[]
            {
                new MySqlParameter("@status", status),
                new MySqlParameter("@id", taskId)
            };

            return _dbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public ProjectTask? GetTaskById(int taskId)
        {
            try
            {
                string query = @"SELECT t.*, u.username as user_name 
                               FROM tasks t 
                               LEFT JOIN users u ON t.user_id = u.id
                               WHERE t.id = @id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@id", taskId)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                if (result.Rows.Count > 0)
                {
                    var row = result.Rows[0];
                    return new ProjectTask
                    {
                        Id = Convert.ToInt32(row["id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        Title = row["title"].ToString() ?? "",
                        Description = row["description"].ToString() ?? "",
                        Status = row["status"].ToString() ?? "pending",
                        Priority = row["priority"].ToString() ?? "medium",
                        EstimatedHours = row["estimated_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["estimated_hours"]),
                        ActualHours = row["actual_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["actual_hours"]),
                        DueDate = Convert.ToDateTime(row["due_date"]),
                        CreatedAt = Convert.ToDateTime(row["created_at"]),
                        UserName = row["user_name"].ToString()
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting task by ID: {ex.Message}");
                return null;
            }
        }

        public List<ProjectTask> GetUserTasks(int userId)
        {
            string query = @"SELECT t.*, u.username as user_name 
                           FROM tasks t 
                           LEFT JOIN users u ON t.user_id = u.id
                           WHERE t.user_id = @user_id
                           ORDER BY 
                             CASE priority 
                               WHEN 'high' THEN 1 
                               WHEN 'medium' THEN 2 
                               WHEN 'low' THEN 3 
                               ELSE 4 
                             END,
                             due_date ASC";
            var parameters = new MySqlParameter[]
            {
                new MySqlParameter("@user_id", userId)
            };

            var result = _dbHelper.ExecuteQuery(query, parameters);
            
            var tasks = new List<ProjectTask>();
            foreach (DataRow row in result.Rows)
            {
                tasks.Add(new ProjectTask
                {
                    Id = Convert.ToInt32(row["id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Title = row["title"].ToString() ?? "",
                    Description = row["description"].ToString() ?? "",
                    Status = row["status"].ToString() ?? "pending",
                    Priority = row["priority"].ToString() ?? "medium",
                    EstimatedHours = row["estimated_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["estimated_hours"]),
                    ActualHours = row["actual_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["actual_hours"]),
                    DueDate = Convert.ToDateTime(row["due_date"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    UserName = row["user_name"].ToString()
                });
            }
            return tasks;
        }

        public List<ProjectTask> GetAllTasks()
        {
            string query = @"SELECT t.*, u.username as user_name 
                           FROM tasks t 
                           LEFT JOIN users u ON t.user_id = u.id
                           ORDER BY t.created_at DESC";
            
            var result = _dbHelper.ExecuteQuery(query);
            
            var tasks = new List<ProjectTask>();
            foreach (DataRow row in result.Rows)
            {
                tasks.Add(new ProjectTask
                {
                    Id = Convert.ToInt32(row["id"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    Title = row["title"].ToString() ?? "",
                    Description = row["description"].ToString() ?? "",
                    Status = row["status"].ToString() ?? "pending",
                    Priority = row["priority"].ToString() ?? "medium",
                    EstimatedHours = row["estimated_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["estimated_hours"]),
                    ActualHours = row["actual_hours"] == DBNull.Value ? 0 : Convert.ToDecimal(row["actual_hours"]),
                    DueDate = Convert.ToDateTime(row["due_date"]),
                    CreatedAt = Convert.ToDateTime(row["created_at"]),
                    UserName = row["user_name"].ToString()
                });
            }
            return tasks;
        }

        public int GetTaskCountByStatus(string status)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM tasks WHERE status = @status";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@status", status)
                };
                
                var result = _dbHelper.ExecuteQuery(query, parameters);
                return Convert.ToInt32(result.Rows[0][0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting task count by status: {ex.Message}");
                return 0;
            }
        }

        public int GetTaskCountByPriority(string priority)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM tasks WHERE priority = @priority";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@priority", priority)
                };
                
                var result = _dbHelper.ExecuteQuery(query, parameters);
                return Convert.ToInt32(result.Rows[0][0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting task count by priority: {ex.Message}");
                return 0;
            }
        }

        public int GetTotalTaskCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM tasks";
                var result = _dbHelper.ExecuteQuery(query);
                return Convert.ToInt32(result.Rows[0][0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting total task count: {ex.Message}");
                return 0;
            }
        }
    }
}