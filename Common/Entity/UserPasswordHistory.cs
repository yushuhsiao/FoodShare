using System;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者密碼歷史記錄表
    /// </summary>
    [TableName("UserPasswordHistory", Database = "FoodShare_User")]
    public class UserPasswordHistory : UserPassword
    {
    }
}

