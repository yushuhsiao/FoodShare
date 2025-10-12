using System;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者密碼表，儲存加密後的密碼
    /// </summary>
    [TableName("UserPassword", Database = "FoodShare_User")]
    public class UserPassword
    {
        /// <summary>
        /// 使用者ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// 密碼建立時間
        /// </summary>
        public DateTime CreateTime { get; set; }
        
        /// <summary>
        /// 密碼過期時間
        /// </summary>
        public int? ExpireTime { get; set; }
        
        /// <summary>
        /// 加密方式編號 (亂數決定，增加安全性)
        /// </summary>
        public int Encrypt { get; set; }
        
        /// <summary>
        /// 加密後的密碼
        /// </summary>
        public string CipherText { get; set; }
    }

    [TableName("UserPasswordHistory", Database = "FoodShare_User")]
    public class UserPasswordHistory : UserPassword
    {
    }
}