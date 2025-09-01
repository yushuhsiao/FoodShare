using System;
using System.Collections.Generic;
using System.Data;

namespace FoodShare.Entity
{
    [TableName("Users")]
    public class Users
    {
        #region 預設帳號密碼, 系統會自動建立

        public const string DefaultUserName = "admin";
        public const string DefaultPassword = "admin";

        #endregion

        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public DateTimeOffset CreateTime { get; set; }
        public DateTimeOffset ModifyTime { get; set; }

        public List<string> Roles { get; set; }
    }
}