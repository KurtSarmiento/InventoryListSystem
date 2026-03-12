using InventoryListSystem.Models.Database;

namespace InventoryListSystem.Repositories.UserRespositories
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        bool UsernameExists(string username);
        void AddUser(User user);
        User ValidateUser(string username, string passwordHash);
    }
}
