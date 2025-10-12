using System;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者詳細資料表，儲存可頻繁異動的額外資訊
    /// </summary>
    [TableName("UserDetail", Database = "FoodShare_User")]
    public class UserDetail
    {
        /// <summary>
        /// 使用者ID
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// Email 地址
        /// </summary>
        public string Email { get; set; }
        
        /// <summary>
        /// 手機號碼
        /// </summary>
        public string Phone { get; set; }
        
        /// <summary>
        /// 備註
        /// </summary>
        public string Remark { get; set; }
        
        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime ModifyTime { get; set; }
    }
}

