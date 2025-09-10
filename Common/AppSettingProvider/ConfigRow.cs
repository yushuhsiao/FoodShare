using System.Data;

namespace FoodShare
{
    [TableName("Config")]
    public class ConfigRow
    {
        public int Id { get; set; }
        public string Key1 { get; set; }
        public string Key2 { get; set; }
        public int Index1 { get; set; }
        public int Index2 { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }

        public ConfigRow Clone() => (ConfigRow)base.MemberwiseClone();
    }
}
