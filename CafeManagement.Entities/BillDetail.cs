namespace CafeManagement.Entities
{
    public class BillDetail
    {
        public int BillDetailId { get; set; }
        public int BillId { get; set; }
        public int DrinkId { get; set; }

        public string DrinkName { get; set; } // 👈 PHỤC VỤ XEM HÓA ĐƠN
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
