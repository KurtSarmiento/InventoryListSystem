using InventoryListSystem.Models.Database;
using InventoryListSystem.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InventoryListSystem.Repositories.UserRespositories
{
    public class UserRepository : IUserRepository
    {
        private readonly InventoryDbContext _context;

        public UserRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public bool UsernameExists(string username)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public User ValidateUser(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return null;

            bool isValid = SecurityHelper.VerifyPassword(password, user.PasswordHash);

            return isValid ? user : null;
        }
    }
}
