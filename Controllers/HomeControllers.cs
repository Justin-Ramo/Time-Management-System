using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TimeManagementSystem.Models;
using TimeManagementSystem.Services;

namespace TimeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserService _userService;
        private readonly TaskService _taskService;
        private readonly TimeEntryService _timeEntryService;

        public HomeController(UserService userService, TaskService taskService, TimeEntryService timeEntryService)
        {
            _userService = userService;
            _taskService = taskService;
            _timeEntryService = timeEntryService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") != null)
            {
                var role = HttpContext.Session.GetString("Role");
                if (role == "admin")
                    return RedirectToAction("AdminDashboard");
                else
                    return RedirectToAction("UserDashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _userService.Login(username, password);
            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);

                if (user.Role == "admin")
                    return RedirectToAction("AdminDashboard");
                else
                    return RedirectToAction("UserDashboard");
            }
            ViewBag.Error = "Invalid credentials!";
            return View("Index");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string Username, string Email, string Password, string confirmPassword)
        {
            Console.WriteLine($"Registration attempt - Username: '{Username}', Email: '{Email}', Password length: {Password?.Length}");
            
            if (string.IsNullOrWhiteSpace(Username) || 
                string.IsNullOrWhiteSpace(Password) || 
                string.IsNullOrWhiteSpace(Email))
            {
                Console.WriteLine("Registration failed: All fields are required!");
                ViewBag.Error = "All fields are required!";
                return View(new User { Username = Username, Email = Email });
            }

            if (Password != confirmPassword)
            {
                Console.WriteLine("Registration failed: Passwords do not match!");
                ViewBag.Error = "Passwords do not match!";
                return View(new User { Username = Username, Email = Email });
            }

            if (Password.Length < 6)
            {
                Console.WriteLine("Registration failed: Password too short!");
                ViewBag.Error = "Password must be at least 6 characters long!";
                return View(new User { Username = Username, Email = Email });
            }

            var user = new User 
            { 
                Username = Username, 
                Password = Password, 
                Email = Email,
                Role = "user"
            };

            Console.WriteLine("Calling UserService.Register...");
            if (_userService.Register(user))
            {
                Console.WriteLine("Registration successful!");
                ViewBag.Success = "Registration successful! Please login.";
                return RedirectToAction("Index");
            }
            
            Console.WriteLine("Registration failed in UserService!");
            ViewBag.Error = "Registration failed! Username or email already exists.";
            return View(new User { Username = Username, Email = Email });
        }

        // In HomeController.cs, update the AdminDashboard action:

public IActionResult AdminDashboard()
{
    if (HttpContext.Session.GetString("Role") != "admin")
        return RedirectToAction("Index");
    
    var users = _userService.GetAllUsers();
    var tasks = _taskService.GetAllTasks();
    
    ViewBag.Username = HttpContext.Session.GetString("Username");
    ViewBag.UserCount = users.Count;
    ViewBag.TaskCount = tasks.Count;
    ViewBag.CompletedTasks = tasks.Count(t => t.Status == "completed");
    ViewBag.InProgressTasks = tasks.Count(t => t.Status == "in_progress");
    ViewBag.PendingTasks = tasks.Count(t => t.Status == "pending");
    ViewBag.HighPriority = tasks.Count(t => t.Priority == "high");
    ViewBag.MediumPriority = tasks.Count(t => t.Priority == "medium");
    ViewBag.LowPriority = tasks.Count(t => t.Priority == "low");
    ViewBag.TotalHours = _timeEntryService.GetTotalHours();
    
    // New notification data
    ViewBag.OverdueTasks = tasks.Count(t => t.DueDate < DateTime.Today && t.Status != "completed");
    ViewBag.OverdueTasksCount = tasks.Count(t => t.DueDate < DateTime.Today && t.Status != "completed");
    ViewBag.PendingTasksCount = tasks.Count(t => t.Status == "pending");
    ViewBag.InProgressTasksCount = tasks.Count(t => t.Status == "in_progress");
    ViewBag.HighPriorityTasksCount = tasks.Count(t => t.Priority == "high" && t.Status != "completed");
    
    // Calculate productivity percentage
    ViewBag.Productivity = ViewBag.TaskCount > 0 ? 
        (ViewBag.CompletedTasks * 100 / ViewBag.TaskCount) : 0;
    
    // Get users with no recent time entries (last 7 days)
    var activeUsers = users.Where(u => 
        _timeEntryService.GetUserTimeEntries(u.Id)
            .Any(te => te.EntryDate >= DateTime.Today.AddDays(-7)))
        .Count();
    ViewBag.ActiveUsersCount = activeUsers;
    ViewBag.NoRecentActivityUsersCount = users.Count - activeUsers;
    
    return View();
}

        public IActionResult UserDashboard()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Index");
            
            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            
            var tasks = _taskService.GetUserTasks(userId);
            var timeEntries = _timeEntryService.GetUserTimeEntries(userId);
            
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.TaskCount = tasks.Count;
            ViewBag.CompletedTasks = tasks.Count(t => t.Status == "completed");
            ViewBag.PendingTasks = tasks.Count(t => t.Status == "pending" || t.Status == "in_progress");
            ViewBag.TotalHours = timeEntries.Sum(t => t.Duration);
            ViewBag.RecentTasks = tasks.Where(t => t.Status != "completed")
                                      .OrderBy(t => t.DueDate)
                                      .Take(5)
                                      .ToList();
            ViewBag.RecentTimeEntries = timeEntries.Take(5).ToList();
            
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}