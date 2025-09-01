using System;
using System.Data;

namespace FoodShare.Entity
{
    [TableName("UserPassword")]
    public class UserPassword
    {
        public int UserId { get; set; }
        public DateTime CreateTime { get; set; }
        public int Encrypt { get; set; }
        public string CipherText { get; set; }
    }
}