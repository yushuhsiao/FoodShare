using System;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 登入歷史記錄表，只允許 INSERT，不可修改或刪除
    /// 存放於 FoodShare_Log 資料庫
    /// </summary>
    [TableName("LoginHistory", Database = "FoodShare_Log")]
    public class LoginHistory
    {
        /// <summary>
        /// 記錄ID（自動編號）
        /// </summary>
        public long Id { get; set; }
        
        /// <summary>
        /// 使用者ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 登入失敗時使用的密碼
        /// </summary>
        public string Password { get; set; }
        
        /// <summary>
        /// 登入時間
        /// </summary>
        public DateTime LoginTime { get; set; }
        
        /// <summary>
        /// 登入 IP 位址
        /// </summary>
        public string IpAddress { get; set; }
        
        /// <summary>
        /// 登入來源（Manager, Member, Vision）
        /// </summary>
        public string Source { get; set; }
        
        /// <summary>
        /// 是否登入成功
        /// </summary>
        public bool IsSuccess { get; set; }
        
        /// <summary>
        /// 失敗原因（登入失敗時記錄）
        /// </summary>
        public string FailReason { get; set; }
    }
}

