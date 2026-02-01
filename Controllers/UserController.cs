using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TimeManagementSystem.Models;
using TimeManagementSystem.Services;

namespace TimeManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");
            
            var users = _userService.GetAllUsers();
            return View(users);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");
            
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user, string confirmPassword)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (string.IsNullOrWhiteSpace(user.Username) || 
                    string.IsNullOrWhiteSpace(user.Password) || 
                    string.IsNullOrWhiteSpace(user.Email))
                {
                    ViewBag.Error = "All fields are required!";
                    return View(user);
                }

                if (user.Password != confirmPassword)
                {
                    ViewBag.Error = "Passwords do not match!";
                    return View(user);
                }

                if (user.Password.Length < 6)
                {
                    ViewBag.Error = "Password must be at least 6 characters long!";
                    return View(user);
                }

                if (!_userService.IsUsernameAvailable(user.Username))
                {
                    ViewBag.Error = "Username already exists!";
                    return View(user);
                }

                if (!_userService.IsEmailAvailable(user.Email))
                {
                    ViewBag.Error = "Email already exists!";
                    return View(user);
                }

                if (ModelState.IsValid)
                {
                    if (_userService.Register(user))
                    {
                        TempData["Success"] = "User created successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Failed to create user!";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            return View(user);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            var user = _userService.GetUserById(id);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Index");
            }

            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (!_userService.IsUsernameAvailable(user.Username, user.Id))
                {
                    ViewBag.Error = "Username already exists!";
                    return View(user);
                }

                if (!_userService.IsEmailAvailable(user.Email, user.Id))
                {
                    ViewBag.Error = "Email already exists!";
                    return View(user);
                }

                if (ModelState.IsValid)
                {
                    if (_userService.UpdateUser(user))
                    {
                        TempData["Success"] = "User updated successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Failed to update user!";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            return View(user);
        }

        public IActionResult ChangePassword(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            var user = _userService.GetUserById(id);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Index");
            }

            ViewBag.UserId = id;
            ViewBag.Username = user.Username;
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(int id, string newPassword, string confirmPassword)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ViewBag.Error = "Password is required!";
                    ViewBag.UserId = id;
                    return View();
                }

                if (newPassword != confirmPassword)
                {
                    ViewBag.Error = "Passwords do not match!";
                    ViewBag.UserId = id;
                    return View();
                }

                if (newPassword.Length < 6)
                {
                    ViewBag.Error = "Password must be at least 6 characters long!";
                    ViewBag.UserId = id;
                    return View();
                }

                if (_userService.UpdateUserPassword(id, newPassword))
                {
                    TempData["Success"] = "Password updated successfully!";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to update password!";
                    ViewBag.UserId = id;
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                ViewBag.UserId = id;
                return View();
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                var currentUserId = HttpContext.Session.GetString("UserId");
                if (currentUserId == id.ToString())
                {
                    TempData["Error"] = "You cannot delete your own account!";
                    return RedirectToAction("Index");
                }

                if (_userService.DeleteUser(id))
                {
                    TempData["Success"] = "User deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete user!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting user: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Index", "Home");

            var user = _userService.GetUserById(id);
            if (user == null)
            {
                TempData["Error"] = "User not found!";
                return RedirectToAction("Index");
            }

            return View(user);
        }
    }
}