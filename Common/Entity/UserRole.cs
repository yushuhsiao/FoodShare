using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者角色表，定義使用者的權限和可操作功能
    /// 注意：Role 不代表身份，而是代表功能權限
    /// </summary>
    [TableName("UserRoles", Database = "FoodShare_User")]
    public class UserRole
    {
        /// <summary>
        /// 使用者ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 角色名稱 (功能權限，例如: ManageStore, OperateCounter, ViewReports)
        /// </summary>
        public string Role { get; set; }
    }
}