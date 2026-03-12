using InventoryListSystem.Models.Database;

namespace InventoryListSystem.Repositories.InventoryRepositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryRepository (InventoryDbContext context)
        {
            _context = context;
        }

        public void AddItem(InventoryItem item)
        {
            _context.InventoryItems.Add(item);
            _context.SaveChanges();
        }

        public void DeleteItem(int id)
        {
            var item = _context.InventoryItems.Find(id);
            if (item != null)
            {
                _context.InventoryItems.Remove(item);
                _context.SaveChanges();
            }
        }

        public InventoryItem GetItemById(int id)
        {
            return _context.InventoryItems.Find(id);
        }

        public List<InventoryItem> GetItemsByUser(int userId, string search, int page, int pageSize)
        {
            return _context.InventoryItems
                .Where(i => i.UserId == userId && (string.IsNullOrEmpty(search) || i.ItemName.Contains(search)))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public int GetTotalItems(int userId, string search)
        {
            return _context.InventoryItems
                .Count(i => i.UserId == userId && (string.IsNullOrEmpty(search) || i.ItemName.Contains(search)));
        }

        public void UpdateItem(InventoryItem item)
        {
            _context.InventoryItems.Update(item);
            _context.SaveChanges();
        }
    }
}
