using InventoryListSystem.Repositories.UserRespositories;
using InventoryListSystem.Models.Database;
using Microsoft.AspNetCore.Mvc;
using InventoryListSystem.Helpers;
using System.Security.Claims;

namespace InventoryListSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            if (_userRepository.UsernameExists(username))
            {
                ViewBag.ErrorMessage = "That username is already taken!";
                return View();
            }

            string hashedPassword = SecurityHelper.HashPassword(password);

            var user = new User
            {
                Username = username,
                PasswordHash = hashedPassword
            };

            _userRepository.AddUser(user);
            ViewBag.SuccessMessage = "Account created successfully!";
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);

            if (user != null)
            {
                bool isValid = SecurityHelper.VerifyPassword(password, user.PasswordHash);

                if (isValid)
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    return RedirectToAction("Index", "Inventory");
                }
            }

            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
