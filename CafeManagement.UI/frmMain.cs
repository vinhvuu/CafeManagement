using System;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    public partial class FrmMain : Form
    {
        private string _username;

        public FrmMain()
        {
            InitializeComponent();
        }

        public FrmMain(string username)
        {
            InitializeComponent();
            _username = username;
        }

        // ========================
        // LOAD FORM
        // ========================
        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_username))
                this.Text = "Cafe Management - " + _username;
        }

        // ========================
        // QUẢN LÝ ĐỒ UỐNG
        // ========================
        private void btnDrink_Click(object sender, EventArgs e)
        {
            FrmDrink frm = new FrmDrink();
            frm.ShowDialog();
        }

        // ========================
        // GỌI MÓN / BÁN HÀNG
        // ========================
        private void btnOrder_Click(object sender, EventArgs e)
        {
            FrmOrder frm = new FrmOrder();
            frm.ShowDialog();
        }

        // ========================
        // BÁO CÁO
        // ========================
        private void btnReport_Click(object sender, EventArgs e)
        {
            FrmReport frm = new FrmReport();
            frm.ShowDialog();
        }

        // ========================
        // ĐĂNG XUẤT
        // ========================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FrmLogin().Show();
        }

        // ========================
        // THOÁT
        // ========================
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnTable_Click(object sender, EventArgs e)
        {
            new FrmTable().ShowDialog();
        }

    }
}
