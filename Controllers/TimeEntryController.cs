using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TimeManagementSystem.Models;
using TimeManagementSystem.Services;
using Microsoft.Extensions.Logging;

namespace TimeManagementSystem.Controllers
{
    public class TimeEntryController : Controller
    {
        private readonly TimeEntryService _timeEntryService;
        private readonly TaskService _taskService;
        private readonly ILogger<TimeEntryController> _logger;

        public TimeEntryController(TimeEntryService timeEntryService, TaskService taskService, ILogger<TimeEntryController> logger)
        {
            _timeEntryService = timeEntryService;
            _taskService = taskService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");
            
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            _logger.LogInformation($"Getting time entries for user ID: {userId}");
            
            var timeEntries = _timeEntryService.GetUserTimeEntries(userId);
            _logger.LogInformation($"Found {timeEntries?.Count ?? 0} time entries");
            
            if (timeEntries == null)
            {
                _logger.LogWarning("Time entries list is null!");
            }
            else if (timeEntries.Count == 0)
            {
                _logger.LogInformation("No time entries found for user");
            }
            
            return View(timeEntries);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");
            
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var tasks = _taskService.GetUserTasks(userId);
            
            _logger.LogInformation($"Loaded {tasks.Count} tasks for user {userId}");
            foreach (var task in tasks)
            {
                _logger.LogInformation($"Task: {task.Id} - {task.Title}");
            }
            
            ViewBag.Tasks = tasks;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TimeEntry timeEntry)
        {
            _logger.LogInformation("=== TIME ENTRY CREATION START ===");
            
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            try
            {
                var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                
                // Log raw form data for debugging
                _logger.LogInformation("=== RAW FORM DATA ===");
                foreach (var key in Request.Form.Keys)
                {
                    _logger.LogInformation($"Form[{key}] = {Request.Form[key]}");
                }
                _logger.LogInformation("=== END RAW FORM DATA ===");
                
                // Manually parse form data
                timeEntry = new TimeEntry();
                timeEntry.UserId = userId;
                
                // Parse TaskId
                if (int.TryParse(Request.Form["TaskId"], out int taskId))
                {
                    timeEntry.TaskId = taskId;
                }
                
                // Parse StartTime - try multiple formats
                if (DateTime.TryParse(Request.Form["StartTime"], out DateTime startTime))
                {
                    timeEntry.StartTime = startTime;
                    _logger.LogInformation($"Parsed StartTime: {timeEntry.StartTime}");
                }
                else
                {
                    _logger.LogWarning($"Failed to parse StartTime: {Request.Form["StartTime"]}");
                    ModelState.AddModelError("StartTime", "Start time is required");
                }
                
                // Parse EndTime
                if (DateTime.TryParse(Request.Form["EndTime"], out DateTime endTime))
                {
                    timeEntry.EndTime = endTime;
                    _logger.LogInformation($"Parsed EndTime: {timeEntry.EndTime}");
                }
                else
                {
                    _logger.LogWarning($"Failed to parse EndTime: {Request.Form["EndTime"]}");
                    ModelState.AddModelError("EndTime", "End time is required");
                }
                
                // Parse EntryDate
                if (DateTime.TryParse(Request.Form["EntryDate"], out DateTime entryDate))
                {
                    timeEntry.EntryDate = entryDate;
                    _logger.LogInformation($"Parsed EntryDate: {timeEntry.EntryDate}");
                }
                else
                {
                    // If no date provided, use today
                    timeEntry.EntryDate = DateTime.Today;
                    _logger.LogInformation($"Set default EntryDate: {timeEntry.EntryDate}");
                }
                
                // Parse Description
                timeEntry.Description = Request.Form["Description"].ToString() ?? "";
                
                _logger.LogInformation($"Time Entry Data Parsed:");
                _logger.LogInformation($"  UserId: {timeEntry.UserId}");
                _logger.LogInformation($"  TaskId: {timeEntry.TaskId}");
                _logger.LogInformation($"  StartTime: {timeEntry.StartTime}");
                _logger.LogInformation($"  EndTime: {timeEntry.EndTime}");
                _logger.LogInformation($"  EntryDate: {timeEntry.EntryDate}");
                _logger.LogInformation($"  Description: {timeEntry.Description}");
                
                // Validate required fields
                if (timeEntry.StartTime == default)
                {
                    ModelState.AddModelError("StartTime", "Start time is required");
                    _logger.LogWarning("Start time is missing");
                }
                
                if (timeEntry.EndTime == default)
                {
                    ModelState.AddModelError("EndTime", "End time is required");
                    _logger.LogWarning("End time is missing");
                }
                
                if (timeEntry.StartTime != default && timeEntry.EndTime != default && timeEntry.EndTime <= timeEntry.StartTime)
                {
                    ModelState.AddModelError("EndTime", "End time must be after start time");
                    _logger.LogWarning("End time is not after start time");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning($"Model validation failed with {ModelState.ErrorCount} errors");
                    foreach (var error in ModelState)
                    {
                        foreach (var err in error.Value.Errors)
                        {
                            _logger.LogWarning($"Error in {error.Key}: {err.ErrorMessage}");
                        }
                    }
                    
                    // Reload tasks for the dropdown
                    var userTasks = _taskService.GetUserTasks(userId);
                    ViewBag.Tasks = userTasks;
                    ViewBag.Error = "Please fix validation errors";
                    return View(timeEntry);
                }

                // Calculate duration
                _logger.LogInformation("Calculating duration...");
                timeEntry.Duration = _timeEntryService.CalculateDuration(timeEntry.StartTime, timeEntry.EndTime);
                _logger.LogInformation($"Duration calculated: {timeEntry.Duration} hours");

                // Log the final time entry data
                _logger.LogInformation($"Final Time Entry Data:");
                _logger.LogInformation($"  TaskId: {timeEntry.TaskId}");
                _logger.LogInformation($"  UserId: {timeEntry.UserId}");
                _logger.LogInformation($"  StartTime: {timeEntry.StartTime}");
                _logger.LogInformation($"  EndTime: {timeEntry.EndTime}");
                _logger.LogInformation($"  Duration: {timeEntry.Duration}");
                _logger.LogInformation($"  EntryDate: {timeEntry.EntryDate}");
                _logger.LogInformation($"  Description: {timeEntry.Description}");

                // Add time entry
                bool result = _timeEntryService.AddTimeEntry(timeEntry);
                
                if (result)
                {
                    _logger.LogInformation("Time entry created successfully!");
                    TempData["Success"] = "Time entry logged successfully!";
                    return RedirectToAction("Index");
                }
                else
                {
                    _logger.LogError("Failed to add time entry to database");
                    ViewBag.Error = "Failed to log time entry. Please try again.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating time entry: {ex.Message}");
                _logger.LogError($"Stack Trace: {ex.StackTrace}");
                ViewBag.Error = $"Error: {ex.Message}";
            }

            // If we get here, something went wrong
            var existingUserId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var userTasksForError = _taskService.GetUserTasks(existingUserId);
            ViewBag.Tasks = userTasksForError;
            
            return View(new TimeEntry());
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            var timeEntry = _timeEntryService.GetTimeEntryById(id);
            if (timeEntry == null)
            {
                TempData["Error"] = "Time entry not found!";
                return RedirectToAction("Index");
            }

            // Check if user has permission to view this time entry
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var role = HttpContext.Session.GetString("Role");
            
            if (timeEntry.UserId != userId && role != "admin")
            {
                TempData["Error"] = "You don't have permission to view this time entry!";
                return RedirectToAction("Index");
            }

            return View(timeEntry);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            try
            {
                var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                var role = HttpContext.Session.GetString("Role");
                
                // Get existing time entry to verify permissions
                var existingEntry = _timeEntryService.GetTimeEntryById(id);
                if (existingEntry == null)
                {
                    TempData["Error"] = "Time entry not found!";
                    return RedirectToAction("Index");
                }

                if (existingEntry.UserId != userId && role != "admin")
                {
                    TempData["Error"] = "You don't have permission to edit this time entry!";
                    return RedirectToAction("Index");
                }

                // Reload tasks for dropdown
                var tasks = _taskService.GetUserTasks(userId);
                ViewBag.Tasks = tasks;
                
                return View(existingEntry);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                _logger.LogError($"Error in Edit GET: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TimeEntry timeEntry)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            try
            {
                var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                var role = HttpContext.Session.GetString("Role");
                
                // Get existing time entry to verify permissions
                var existingEntry = _timeEntryService.GetTimeEntryById(id);
                if (existingEntry == null)
                {
                    TempData["Error"] = "Time entry not found!";
                    return RedirectToAction("Index");
                }

                if (existingEntry.UserId != userId && role != "admin")
                {
                    TempData["Error"] = "You don't have permission to edit this time entry!";
                    return RedirectToAction("Index");
                }

                if (ModelState.IsValid)
                {
                    // Keep the original user ID and set the ID
                    timeEntry.Id = id;
                    timeEntry.UserId = existingEntry.UserId;
                    
                    // Recalculate duration
                    timeEntry.Duration = _timeEntryService.CalculateDuration(timeEntry.StartTime, timeEntry.EndTime);
                    
                    // Use the UpdateTimeEntry method
                    bool result = _timeEntryService.UpdateTimeEntry(timeEntry);
                    
                    if (result)
                    {
                        TempData["Success"] = "Time entry updated successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Failed to update time entry!";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                _logger.LogError($"Error in Edit POST: {ex.Message}");
            }

            // Reload tasks for dropdown
            var userIdReload = int.Parse(HttpContext.Session.GetString("UserId")!);
            var tasks = _taskService.GetUserTasks(userIdReload);
            ViewBag.Tasks = tasks;
            
            return View(timeEntry);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index", "Home");

            try
            {
                var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                var role = HttpContext.Session.GetString("Role");
                
                // Get the time entry to verify permissions
                var timeEntry = _timeEntryService.GetTimeEntryById(id);
                if (timeEntry == null)
                {
                    TempData["Error"] = "Time entry not found!";
                    return RedirectToAction("Index");
                }

                if (timeEntry.UserId != userId && role != "admin")
                {
                    TempData["Error"] = "You don't have permission to delete this time entry!";
                    return RedirectToAction("Index");
                }

                if (_timeEntryService.DeleteTimeEntry(id))
                {
                    TempData["Success"] = "Time entry deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete time entry!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}