using CafeManagement.BLL;
using CafeManagement.Entities;

namespace CafeManagement.UI
{
    public partial class FrmOrder : Form
    {
        private DrinkBLL drinkBLL = new DrinkBLL();
        private BillBLL billBLL = new BillBLL();

        private List<BillDetail> orderDetails = new List<BillDetail>();

        public FrmOrder()
        {
            InitializeComponent();
        }

        private async void FrmOrder_Load(object sender, EventArgs e)
        {
            cboTable.Items.AddRange(new object[]
            {
                "Bàn 1","Bàn 2","Bàn 3","Bàn 4"
            });

            dgvDrink.DataSource = await drinkBLL.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvDrink.CurrentRow == null) return;

            int drinkId = (int)dgvDrink.CurrentRow.Cells["DrinkId"].Value;
            string name = dgvDrink.CurrentRow.Cells["DrinkName"].Value.ToString();
            decimal price = (decimal)dgvDrink.CurrentRow.Cells["Price"].Value;
            int qty = (int)numQty.Value;

            orderDetails.Add(new BillDetail
            {
                DrinkId = drinkId,
                Quantity = qty,
                Price = price
            });

            dgvOrder.Rows.Add(name, qty, price, qty * price);
            UpdateTotal();
        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (cboTable.SelectedIndex < 0 || orderDetails.Count == 0)
            {
                MessageBox.Show("Thiếu thông tin");
                return;
            }

            Bill bill = new Bill
            {
                TableId = cboTable.SelectedIndex + 1,
                TotalAmount = orderDetails.Sum(x => x.Quantity * x.Price)
            };

            await billBLL.CreateBillAsync(bill, orderDetails);

            MessageBox.Show("Thanh toán thành công");
            Close();
        }

        private void UpdateTotal()
        {
            lblTotal.Text = "Tổng tiền: " +
                orderDetails.Sum(x => x.Quantity * x.Price).ToString("N0");
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
