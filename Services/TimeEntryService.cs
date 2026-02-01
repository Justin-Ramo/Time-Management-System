using MySql.Data.MySqlClient;
using TimeManagementSystem.Models;
using System.Data;
using Microsoft.Extensions.Logging;

namespace TimeManagementSystem.Services
{
    public class TimeEntryService
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly ILogger<TimeEntryService> _logger;

        public TimeEntryService(DatabaseHelper dbHelper, ILogger<TimeEntryService> logger)
        {
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public bool AddTimeEntry(TimeEntry timeEntry)
        {
            try
            {
                _logger.LogInformation("=== ADD TIME ENTRY START ===");
                _logger.LogInformation($"TaskId: {timeEntry.TaskId}");
                _logger.LogInformation($"UserId: {timeEntry.UserId}");
                _logger.LogInformation($"StartTime: {timeEntry.StartTime}");
                _logger.LogInformation($"EndTime: {timeEntry.EndTime}");
                _logger.LogInformation($"Duration: {timeEntry.Duration}");
                _logger.LogInformation($"EntryDate: {timeEntry.EntryDate}");
                _logger.LogInformation($"Description: {timeEntry.Description}");

                string query = @"INSERT INTO time_entries (task_id, user_id, start_time, end_time, duration, description, entry_date) 
                               VALUES (@task_id, @user_id, @start_time, @end_time, @duration, @description, @entry_date)";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@task_id", timeEntry.TaskId == 0 ? DBNull.Value : timeEntry.TaskId), // Handle optional task
                    new MySqlParameter("@user_id", timeEntry.UserId),
                    new MySqlParameter("@start_time", timeEntry.StartTime),
                    new MySqlParameter("@end_time", timeEntry.EndTime),
                    new MySqlParameter("@duration", timeEntry.Duration),
                    new MySqlParameter("@description", timeEntry.Description ?? ""),
                    new MySqlParameter("@entry_date", timeEntry.EntryDate)
                };

                _logger.LogInformation($"Executing SQL: {query}");
                
                int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
                bool success = rowsAffected > 0;
                
                if (success)
                {
                    _logger.LogInformation("=== TIME ENTRY ADDED SUCCESSFULLY ===");
                }
                else
                {
                    _logger.LogError("=== FAILED TO ADD TIME ENTRY - No rows affected ===");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"=== ERROR ADDING TIME ENTRY ===");
                _logger.LogError($"Message: {ex.Message}");
                _logger.LogError($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner Exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        // ADD THIS NEW METHOD - Update Time Entry
        // Already exists in your file, ensure this method is present:
public bool UpdateTimeEntry(TimeEntry timeEntry)
{
    try
    {
        _logger.LogInformation("=== UPDATE TIME ENTRY START ===");
        _logger.LogInformation($"TimeEntry ID: {timeEntry.Id}");
        _logger.LogInformation($"TaskId: {timeEntry.TaskId}");
        _logger.LogInformation($"UserId: {timeEntry.UserId}");
        _logger.LogInformation($"StartTime: {timeEntry.StartTime}");
        _logger.LogInformation($"EndTime: {timeEntry.EndTime}");
        _logger.LogInformation($"Duration: {timeEntry.Duration}");
        _logger.LogInformation($"EntryDate: {timeEntry.EntryDate}");

        string query = @"UPDATE time_entries 
                        SET task_id = @task_id, 
                            start_time = @start_time, 
                            end_time = @end_time, 
                            duration = @duration, 
                            description = @description, 
                            entry_date = @entry_date
                        WHERE id = @id";
        
        var parameters = new MySqlParameter[]
        {
            new MySqlParameter("@task_id", timeEntry.TaskId == 0 ? DBNull.Value : timeEntry.TaskId),
            new MySqlParameter("@start_time", timeEntry.StartTime),
            new MySqlParameter("@end_time", timeEntry.EndTime),
            new MySqlParameter("@duration", timeEntry.Duration),
            new MySqlParameter("@description", timeEntry.Description ?? ""),
            new MySqlParameter("@entry_date", timeEntry.EntryDate),
            new MySqlParameter("@id", timeEntry.Id)
        };

        _logger.LogInformation($"Executing SQL: {query}");
        
        int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
        bool success = rowsAffected > 0;
        
        if (success)
        {
            _logger.LogInformation("=== TIME ENTRY UPDATED SUCCESSFULLY ===");
        }
        else
        {
            _logger.LogError("=== FAILED TO UPDATE TIME ENTRY - No rows affected ===");
        }
        
        return success;
    }
    catch (Exception ex)
    {
        _logger.LogError($"=== ERROR UPDATING TIME ENTRY ===");
        _logger.LogError($"Message: {ex.Message}");
        _logger.LogError($"Stack Trace: {ex.StackTrace}");
        return false;
    }
}

        public List<TimeEntry> GetUserTimeEntries(int userId)
        {
            try
            {
                _logger.LogInformation($"Getting time entries for user ID: {userId}");
                
                string query = @"SELECT te.*, t.title as task_title 
                               FROM time_entries te 
                               LEFT JOIN tasks t ON te.task_id = t.id 
                               WHERE te.user_id = @user_id
                               ORDER BY te.entry_date DESC, te.start_time DESC";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", userId)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                var timeEntries = new List<TimeEntry>();
                foreach (DataRow row in result.Rows)
                {
                    timeEntries.Add(new TimeEntry
                    {
                        Id = Convert.ToInt32(row["id"]),
                        TaskId = row["task_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["task_id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        StartTime = Convert.ToDateTime(row["start_time"]),
                        EndTime = Convert.ToDateTime(row["end_time"]),
                        Duration = Convert.ToDecimal(row["duration"]),
                        Description = row["description"].ToString() ?? "",
                        EntryDate = Convert.ToDateTime(row["entry_date"]),
                        TaskTitle = row["task_title"].ToString() ?? "No Task"
                    });
                }
                
                _logger.LogInformation($"Found {timeEntries.Count} time entries for user {userId}");
                return timeEntries;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user time entries for user {userId}: {ex.Message}");
                return new List<TimeEntry>();
            }
        }

        public decimal CalculateDuration(DateTime startTime, DateTime endTime)
        {
            try
            {
                if (endTime <= startTime)
                    throw new ArgumentException("End time must be after start time");
                    
                var duration = endTime - startTime;
                decimal totalHours = (decimal)duration.TotalHours;
                
                _logger.LogInformation($"Calculated duration: {totalHours} hours (Start: {startTime}, End: {endTime})");
                return totalHours;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calculating duration: {ex.Message}");
                throw;
            }
        }

        public decimal GetTotalHoursByUser(int userId)
        {
            try
            {
                var timeEntries = GetUserTimeEntries(userId);
                decimal total = timeEntries.Sum(t => t.Duration);
                
                _logger.LogInformation($"Total hours for user {userId}: {total}");
                return total;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting total hours by user {userId}: {ex.Message}");
                return 0;
            }
        }

        public decimal GetTotalHours()
        {
            try
            {
                string query = "SELECT SUM(duration) as total_hours FROM time_entries";
                var result = _dbHelper.ExecuteQuery(query);
                
                decimal totalHours = 0;
                if (result.Rows.Count > 0 && result.Rows[0]["total_hours"] != DBNull.Value)
                {
                    totalHours = Convert.ToDecimal(result.Rows[0]["total_hours"]);
                }
                
                _logger.LogInformation($"Total hours across all users: {totalHours}");
                return totalHours;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting total hours: {ex.Message}");
                return 0;
            }
        }

        public List<TimeEntry> GetRecentUserTimeEntries(int userId, int count = 5)
        {
            try
            {
                _logger.LogInformation($"Getting recent {count} time entries for user {userId}");
                
                string query = @"SELECT te.*, t.title as task_title 
                               FROM time_entries te 
                               LEFT JOIN tasks t ON te.task_id = t.id 
                               WHERE te.user_id = @user_id
                               ORDER BY te.entry_date DESC, te.start_time DESC
                               LIMIT @count";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", userId),
                    new MySqlParameter("@count", count)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                var timeEntries = new List<TimeEntry>();
                foreach (DataRow row in result.Rows)
                {
                    timeEntries.Add(new TimeEntry
                    {
                        Id = Convert.ToInt32(row["id"]),
                        TaskId = row["task_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["task_id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        StartTime = Convert.ToDateTime(row["start_time"]),
                        EndTime = Convert.ToDateTime(row["end_time"]),
                        Duration = Convert.ToDecimal(row["duration"]),
                        Description = row["description"].ToString() ?? "",
                        EntryDate = Convert.ToDateTime(row["entry_date"]),
                        TaskTitle = row["task_title"].ToString() ?? "No Task"
                    });
                }
                
                _logger.LogInformation($"Found {timeEntries.Count} recent time entries for user {userId}");
                return timeEntries;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting recent time entries for user {userId}: {ex.Message}");
                return new List<TimeEntry>();
            }
        }

        public bool DeleteTimeEntry(int id)
        {
            try
            {
                _logger.LogInformation($"Deleting time entry with ID: {id}");
                
                string query = "DELETE FROM time_entries WHERE id = @id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@id", id)
                };

                int rowsAffected = _dbHelper.ExecuteNonQuery(query, parameters);
                bool success = rowsAffected > 0;
                
                if (success)
                {
                    _logger.LogInformation($"Time entry {id} deleted successfully");
                }
                else
                {
                    _logger.LogWarning($"Failed to delete time entry {id} - No rows affected");
                }
                
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting time entry {id}: {ex.Message}");
                return false;
            }
        }

        public TimeEntry? GetTimeEntryById(int id)
        {
            try
            {
                _logger.LogInformation($"Getting time entry by ID: {id}");
                
                string query = @"SELECT te.*, t.title as task_title 
                               FROM time_entries te 
                               LEFT JOIN tasks t ON te.task_id = t.id 
                               WHERE te.id = @id";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@id", id)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                if (result.Rows.Count > 0)
                {
                    var row = result.Rows[0];
                    var timeEntry = new TimeEntry
                    {
                        Id = Convert.ToInt32(row["id"]),
                        TaskId = row["task_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["task_id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        StartTime = Convert.ToDateTime(row["start_time"]),
                        EndTime = Convert.ToDateTime(row["end_time"]),
                        Duration = Convert.ToDecimal(row["duration"]),
                        Description = row["description"].ToString() ?? "",
                        EntryDate = Convert.ToDateTime(row["entry_date"]),
                        TaskTitle = row["task_title"].ToString() ?? "No Task"
                    };
                    
                    _logger.LogInformation($"Found time entry {id} for user {timeEntry.UserId}");
                    return timeEntry;
                }
                
                _logger.LogWarning($"Time entry {id} not found");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting time entry by ID {id}: {ex.Message}");
                return null;
            }
        }

        // NEW METHOD: Get time entries by date range
        public List<TimeEntry> GetTimeEntriesByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            try
            {
                _logger.LogInformation($"Getting time entries for user {userId} from {startDate} to {endDate}");
                
                string query = @"SELECT te.*, t.title as task_title 
                               FROM time_entries te 
                               LEFT JOIN tasks t ON te.task_id = t.id 
                               WHERE te.user_id = @user_id 
                               AND te.entry_date BETWEEN @start_date AND @end_date
                               ORDER BY te.entry_date DESC, te.start_time DESC";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", userId),
                    new MySqlParameter("@start_date", startDate),
                    new MySqlParameter("@end_date", endDate)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                var timeEntries = new List<TimeEntry>();
                foreach (DataRow row in result.Rows)
                {
                    timeEntries.Add(new TimeEntry
                    {
                        Id = Convert.ToInt32(row["id"]),
                        TaskId = row["task_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["task_id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        StartTime = Convert.ToDateTime(row["start_time"]),
                        EndTime = Convert.ToDateTime(row["end_time"]),
                        Duration = Convert.ToDecimal(row["duration"]),
                        Description = row["description"].ToString() ?? "",
                        EntryDate = Convert.ToDateTime(row["entry_date"]),
                        TaskTitle = row["task_title"].ToString() ?? "No Task"
                    });
                }
                
                _logger.LogInformation($"Found {timeEntries.Count} time entries in date range");
                return timeEntries;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting time entries by date range: {ex.Message}");
                return new List<TimeEntry>();
            }
        }

        // NEW METHOD: Get time entries summary by task
        public Dictionary<int, decimal> GetTimeSummaryByTask(int userId)
        {
            try
            {
                _logger.LogInformation($"Getting time summary by task for user {userId}");
                
                string query = @"SELECT task_id, SUM(duration) as total_hours 
                               FROM time_entries 
                               WHERE user_id = @user_id AND task_id IS NOT NULL
                               GROUP BY task_id";
                
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@user_id", userId)
                };

                var result = _dbHelper.ExecuteQuery(query, parameters);
                
                var summary = new Dictionary<int, decimal>();
                foreach (DataRow row in result.Rows)
                {
                    int taskId = Convert.ToInt32(row["task_id"]);
                    decimal totalHours = Convert.ToDecimal(row["total_hours"]);
                    summary[taskId] = totalHours;
                }
                
                _logger.LogInformation($"Found time summary for {summary.Count} tasks");
                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting time summary by task: {ex.Message}");
                return new Dictionary<int, decimal>();
            }
        }
    }
}