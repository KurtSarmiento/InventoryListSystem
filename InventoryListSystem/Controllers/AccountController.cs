using InventoryListSystem.Repositories.UserRespositories;
using InventoryListSystem.Models.Database;
using Microsoft.AspNetCore.Mvc;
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
            try
            {
                if (_userRepository.UsernameExists(username) == false)
                {
                    var user = new User
                    {
                        Username = username,
                        PasswordHash = password
                    };

                    _userRepository.AddUser(user);
                    ViewBag.SuccessMessage = "User registered successfully";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }

            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (ModelState.IsValid)
            {
                var res = _userRepository.ValidateUser(username, password);

                if (res != null)
                {
                    HttpContext.Session.SetInt32("UserId", res.Id);
                    return RedirectToAction("Index", "Inventory");
                }
            }
            else
            {
                ViewBag.Error = "Username & Password does not match";
                return View(_userRepository.GetByUsername(username));
            }
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
