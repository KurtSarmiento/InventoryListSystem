using InventoryListSystem.Models.Database;
using InventoryListSystem.Repositories.InventoryRepositories;
using Microsoft.AspNetCore.Mvc;

namespace InventoryListSystem.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryController(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public IActionResult Index(string search, int page = 1)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            int pageSize = 10;
            var items = _inventoryRepository.GetItemsByUser(userId.Value, search, page, pageSize);

            ViewBag.TotalItems = _inventoryRepository.GetTotalItems(userId.Value, search);
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search;

            return View(items);
        }

        [HttpPost]
        public IActionResult Create(string itemName, int quantity, decimal price)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var newItem = new InventoryItem
            {
                ItemName = itemName,
                Quantity = quantity,
                Price = price,
                UserId = userId.Value
            };

            _inventoryRepository.AddItem(newItem);

            TempData["SuccessMessage"] = "Item added to inventory!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var item = _inventoryRepository.GetItemById(id);
            if (item != null && item.UserId == userId.Value)
            {
                _inventoryRepository.DeleteItem(id);
                TempData["SuccessMessage"] = "Item removed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unauthorized action or item not found.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}