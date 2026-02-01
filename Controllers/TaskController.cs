using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TimeManagementSystem.Models;
using TimeManagementSystem.Services;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;

namespace TimeManagementSystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly TaskService _taskService;
        private readonly UserService _userService;
        private readonly ILogger<TaskController> _logger;
        private readonly DatabaseHelper _dbHelper;

        public TaskController(TaskService taskService, UserService userService, ILogger<TaskController> logger, DatabaseHelper dbHelper)
        {
            _taskService = taskService;
            _userService = userService;
            _logger = logger;
            _dbHelper = dbHelper;
        }

        public IActionResult MyTasks()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");
            
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var tasks = _taskService.GetUserTasks(userId);
            return View(tasks);
        }

        public IActionResult AllTasks()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");
            
            var tasks = _taskService.GetAllTasks();
            return View(tasks);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            var users = _userService.GetAllUsers();
            _logger.LogInformation($"Loaded {users.Count} users for dropdown");
            
            ViewBag.Users = users;
            
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProjectTask task)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            var users = _userService.GetAllUsers();
            ViewBag.Users = users;

            try
            {
                _logger.LogInformation("=== TASK CREATION START ===");
                _logger.LogInformation($"Model Title: {task.Title}");
                _logger.LogInformation($"Model UserId: {task.UserId}");
                _logger.LogInformation($"Model DueDate: {task.DueDate}");

                // Manual validation
                bool isValid = true;
                
                // Check Title
                if (string.IsNullOrWhiteSpace(task.Title))
                {
                    _logger.LogWarning("Title is empty");
                    ModelState.AddModelError("Title", "Title is required");
                    isValid = false;
                }
                
                // Check UserId
                if (task.UserId <= 0)
                {
                    _logger.LogWarning("UserId is not selected or invalid");
                    ModelState.AddModelError("UserId", "Please select a user");
                    isValid = false;
                }
                else
                {
                    // Verify user exists
                    var userExists = users.Any(u => u.Id == task.UserId);
                    if (!userExists)
                    {
                        _logger.LogWarning($"User with ID {task.UserId} does not exist");
                        ModelState.AddModelError("UserId", "Selected user does not exist");
                        isValid = false;
                    }
                }
                
                // Handle DueDate
                if (task.DueDate == default)
                {
                    // Try to get from form data
                    var dueDateString = Request.Form["DueDate"];
                    _logger.LogInformation($"DueDate from form: '{dueDateString}'");
                    
                    if (!string.IsNullOrEmpty(dueDateString) && DateTime.TryParse(dueDateString, out DateTime parsedDate))
                    {
                        task.DueDate = parsedDate;
                        _logger.LogInformation($"Parsed DueDate from form: {task.DueDate}");
                    }
                    else
                    {
                        _logger.LogWarning("DueDate is not provided or invalid");
                        ModelState.AddModelError("DueDate", "Due date is required");
                        isValid = false;
                    }
                }
                
                // Validate DueDate range
                if (task.DueDate != default && task.DueDate < DateTime.Today)
                {
                    _logger.LogWarning($"DueDate {task.DueDate} is in the past");
                    ModelState.AddModelError("DueDate", "Due date cannot be in the past");
                    isValid = false;
                }

                if (!isValid)
                {
                    _logger.LogWarning($"Validation failed with {ModelState.ErrorCount} errors");
                    ViewBag.Error = "Please fix validation errors";
                    return View(task);
                }

                // Set default values if not provided
                task.Status = task.Status ?? "pending";
                task.Priority = task.Priority ?? "medium";
                task.ActualHours = 0;
                
                // Ensure EstimatedHours is valid
                if (task.EstimatedHours < 0) 
                    task.EstimatedHours = 1;

                _logger.LogInformation($"Final task data: Title='{task.Title}', UserId={task.UserId}, DueDate={task.DueDate}");

                // Call service to create task
                bool result = _taskService.CreateTask(task);
                
                if (result)
                {
                    _logger.LogInformation($"Task created successfully: {task.Title}");
                    TempData["Success"] = "Task created successfully!";
                    return RedirectToAction("AllTasks");
                }
                else
                {
                    _logger.LogError("TaskService.CreateTask returned false");
                    ViewBag.Error = "Failed to create task. Please try again.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating task: {ex.Message}");
                ViewBag.Error = $"Error creating task: {ex.Message}";
            }

            _logger.LogWarning("Returning to Create view with errors");
            return View(task);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int taskId, string status)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            try
            {
                if (_taskService.UpdateTaskStatus(taskId, status))
                {
                    TempData["Success"] = "Task status updated successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to update task status!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating task status: {ex.Message}";
            }

            return RedirectToAction("MyTasks");
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            var task = _taskService.GetTaskById(id);
            if (task == null)
            {
                TempData["Error"] = "Task not found!";
                
                // Redirect based on user role
                if (HttpContext.Session.GetString("Role") == "admin")
                    return RedirectToAction("AllTasks");
                else
                    return RedirectToAction("MyTasks");
            }

            // Check if user has permission to view this task
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var role = HttpContext.Session.GetString("Role");
            
            if (task.UserId != userId && role != "admin")
            {
                TempData["Error"] = "You don't have permission to view this task!";
                return RedirectToAction("MyTasks");
            }

            return View(task);
        }

        // Edit Task - GET
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");
            
            var task = _taskService.GetTaskById(id);
            if (task == null)
            {
                TempData["Error"] = "Task not found!";
                return RedirectToAction("AllTasks");
            }
            
            var users = _userService.GetAllUsers();
            ViewBag.Users = users;
            
            return View(task);
        }

        // Edit Task - POST
        // Edit Task - POST
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Edit(int id, ProjectTask task)
{
    if (HttpContext.Session.GetString("Role") != "admin")
        return RedirectToAction("Index", "Home");
    
    var users = _userService.GetAllUsers();
    ViewBag.Users = users;
    
    try
    {
        _logger.LogInformation("=== TASK UPDATE START ===");
        _logger.LogInformation($"Editing task ID from route: {id}");
        
        // Log all form data for debugging
        _logger.LogInformation("=== RAW FORM DATA ===");
        foreach (var key in Request.Form.Keys)
        {
            _logger.LogInformation($"Form[{key}] = {Request.Form[key]}");
        }
        _logger.LogInformation("=== END RAW FORM DATA ===");
        
        // Get the task ID from the form or route
        int taskId = id;
        var taskIdFromForm = Request.Form["Id"];
        if (!string.IsNullOrEmpty(taskIdFromForm) && int.TryParse(taskIdFromForm, out int formTaskId))
        {
            taskId = formTaskId;
        }
        
        // Get existing task to preserve created_at and actual hours
        var existingTask = _taskService.GetTaskById(taskId);
        if (existingTask == null)
        {
            TempData["Error"] = "Task not found!";
            return RedirectToAction("AllTasks");
        }
        
        // Manual validation - parse form data manually
        bool isValid = true;
        List<string> errors = new List<string>();
        
        // Initialize variables with defaults
        string title = "";
        int userId = 0;
        DateTime dueDate = DateTime.MinValue;
        decimal estimatedHours = 0;
        string description = "";
        string status = "pending";
        string priority = "medium";
        
        // Parse Title
        title = Request.Form["Title"].ToString().Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            errors.Add("Title is required");
            isValid = false;
        }
        
        // Parse UserId
        var userIdStr = Request.Form["UserId"].ToString();
        if (string.IsNullOrWhiteSpace(userIdStr) || !int.TryParse(userIdStr, out userId))
        {
            errors.Add("Please select a valid user");
            isValid = false;
        }
        else
        {
            // Verify user exists
            var userExists = users.Any(u => u.Id == userId);
            if (!userExists)
            {
                errors.Add("Selected user does not exist");
                isValid = false;
            }
        }
        
        // Parse DueDate
        var dueDateStr = Request.Form["DueDate"].ToString();
        if (string.IsNullOrWhiteSpace(dueDateStr) || !DateTime.TryParse(dueDateStr, out dueDate))
        {
            errors.Add("Valid due date is required");
            isValid = false;
        }
        else if (dueDate < DateTime.Today)
        {
            errors.Add("Due date cannot be in the past");
            isValid = false;
        }
        
        // Parse EstimatedHours
        var estimatedHoursStr = Request.Form["EstimatedHours"].ToString();
        if (!string.IsNullOrWhiteSpace(estimatedHoursStr) && decimal.TryParse(estimatedHoursStr, out estimatedHours))
        {
            // Valid estimated hours - variable already assigned
        }
        else
        {
            estimatedHours = existingTask.EstimatedHours;
        }
        
        // Parse other fields
        description = Request.Form["Description"].ToString() ?? "";
        status = Request.Form["Status"].ToString() ?? "pending";
        priority = Request.Form["Priority"].ToString() ?? "medium";
        
        if (!isValid)
        {
            _logger.LogWarning($"Validation failed with {errors.Count} errors: {string.Join(", ", errors)}");
            ViewBag.Error = string.Join("<br>", errors);
            
            // Reconstruct the task object for the view
            var taskForView = new ProjectTask
            {
                Id = taskId,
                Title = title,
                UserId = userId,
                Description = description,
                DueDate = dueDate == DateTime.MinValue ? existingTask.DueDate : dueDate,
                Status = status,
                Priority = priority,
                EstimatedHours = estimatedHours,
                CreatedAt = existingTask.CreatedAt,
                ActualHours = existingTask.ActualHours,
                UserName = existingTask.UserName
            };
            
            return View(taskForView);
        }
        
        // Create updated task object
        var updatedTask = new ProjectTask
        {
            Id = taskId,
            Title = title,
            UserId = userId,
            Description = description,
            DueDate = dueDate,
            Status = status,
            Priority = priority,
            EstimatedHours = estimatedHours,
            CreatedAt = existingTask.CreatedAt,
            ActualHours = existingTask.ActualHours
        };
        
        // Call service to update task
        bool result = _taskService.UpdateTask(updatedTask);
        
        if (result)
        {
            _logger.LogInformation($"Task updated successfully: {title}");
            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction("AllTasks");
        }
        else
        {
            _logger.LogError("Failed to update task in database");
            ViewBag.Error = "Failed to update task. Please try again.";
            
            // Return the task with current values
            updatedTask.UserName = existingTask.UserName;
            return View(updatedTask);
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating task: {ex.Message}");
        ViewBag.Error = $"Error: {ex.Message}";
        
        // Try to get the task from database to return to view
        var existingTask = _taskService.GetTaskById(id);
        if (existingTask != null)
        {
            return View(existingTask);
        }
    }
    
    return RedirectToAction("AllTasks");
}

        // Delete Task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");
            
            try
            {
                bool result = DeleteTaskFromDatabase(id);
                
                if (result)
                {
                    TempData["Success"] = "Task deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete task!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }
            
            return RedirectToAction("AllTasks");
        }

        private bool DeleteTaskFromDatabase(int taskId)
        {
            try
            {
                // First delete related time entries
                string deleteTimeEntries = "DELETE FROM time_entries WHERE task_id = @task_id";
                var timeEntryParams = new MySqlParameter[]
                {
                    new MySqlParameter("@task_id", taskId)
                };
                _dbHelper.ExecuteNonQuery(deleteTimeEntries, timeEntryParams);
                
                // Then delete the task
                string deleteTask = "DELETE FROM tasks WHERE id = @id";
                var taskParams = new MySqlParameter[]
                {
                    new MySqlParameter("@id", taskId)
                };
                
                int rowsAffected = _dbHelper.ExecuteNonQuery(deleteTask, taskParams);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting task: {ex.Message}");
                return false;
            }
        }
    }
}