namespace CafeManagement.Entities
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableName { get; set; }
        public string Status { get; set; } // "Trống" | "Đang phục vụ"
    }
}
