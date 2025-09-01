using System.Data;

namespace FoodShare.Entity
{
    [TableName("UserRoles")]
    public class UserRole
    {
        public int UserId { get; set; }
        public string Role { get; set; }
    }
}