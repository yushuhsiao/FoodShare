using System;
using System.Collections.Generic;
using System.Data;

namespace FoodShare.Entity
{
    /// <summary>
    /// 使用者階層關係表 (Closure Table)，記錄所有祖先關係
    /// 此表為衍生資料，可從 Users.ParentId 重建
    /// </summary>
    [TableName("UserHierarchy", Database = "FoodShare_User")]
    public class UserHierarchy
    {
        /// <summary>
        /// 使用者ID (子孫節點)
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// 祖先節點ID
        /// </summary>
        public int ParentId { get; set; }
        
        /// <summary>
        /// 與祖先的距離 (1=父, 2=祖父, 3=曾祖父...)
        /// </summary>
        public int Depth { get; set; }
    }
}