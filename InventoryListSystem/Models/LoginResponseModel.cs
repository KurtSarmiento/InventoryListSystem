namespace InventoryListSystem.Models
{
    public class LoginResponseModel
    {
        public int UserId { get; set; }

        public bool LoginSuccessful { get; set; } = false;
    }
}
