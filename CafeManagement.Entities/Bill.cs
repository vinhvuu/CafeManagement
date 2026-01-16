namespace CafeManagement.Entities
{
    public class Bill
    {
        public int BillId { get; set; }
        public int TableId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
