using System;
using System.Collections.Generic;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者主表，記錄帳號基本資料和樹狀結構關係
    /// </summary>
    [TableName("Users", Database = "FoodShare_User")]
    public class Users
    {
        #region 預設帳號密碼, 系統會自動建立

        public const string DefaultUserName = "admin";
        public const string DefaultPassword = "admin";

        #endregion

        /// <summary>
        /// 使用者ID
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 父節點ID，實現樹狀結構。UserId=1 的 ParentId=0 (唯一特例)
        /// </summary>
        public int ParentId { get; set; }
        
        /// <summary>
        /// 是否為管理實體帳號（商家帳號）
        /// true = 商家實體帳號（不可登入，擁有帳務資料）
        /// false = 可登入的操作帳號（店長、員工、會員、平台員工）
        /// </summary>
        public bool IsAdmin { get; set; }
        
        /// <summary>
        /// 登入帳號
        /// </summary>
        public string UserName { get; set; }
        
        /// <summary>
        /// 顯示名稱
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// 使用者狀態
        /// </summary>
        public UserStatus Status { get; set; }
        
        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreateTime { get; set; }
        
        /// <summary>
        /// 建立者 UserId
        /// </summary>
        public int CreatedBy { get; set; }
        
        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime ModifyTime { get; set; }
        
        /// <summary>
        /// 修改者 UserId
        /// </summary>
        public int ModifiedBy { get; set; }
        public string Password { get; internal set; }
        public List<string> Roles { get; internal set; }
    }

    public enum UserStatus
    {
        /// <summary>
        /// 創建
        /// </summary>
        Created = 0,
        /// <summary>
        /// 啟用
        /// </summary>
        Active = 1,
        /// <summary>
        /// 禁用
        /// </summary>
        Disabled = 2,
        /// <summary>
        /// 刪除
        /// </summary>
        Delete = -1,
    }
}