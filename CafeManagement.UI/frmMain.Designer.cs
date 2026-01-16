using System.Drawing;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        private Button btnDrink;
        private Button btnTable;
        private Button btnOrder;
        private Button btnReport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnDrink = new Button();
            btnTable = new Button();
            btnOrder = new Button();
            btnReport = new Button();

            SuspendLayout();

            // btnDrink
            btnDrink.Text = "Quản lý đồ uống";
            btnDrink.Size = new Size(180, 40);
            btnDrink.Location = new Point(40, 30);
            btnDrink.Click += btnDrink_Click;

            // btnTable
            btnTable.Text = "Quản lý bàn";
            btnTable.Size = new Size(180, 40);
            btnTable.Location = new Point(40, 80);
            btnTable.Click += btnTable_Click;

            // btnOrder
            btnOrder.Text = "Gọi món / Thanh toán";
            btnOrder.Size = new Size(180, 40);
            btnOrder.Location = new Point(40, 130);
            btnOrder.Click += btnOrder_Click;

            // btnReport
            btnReport.Text = "Báo cáo doanh thu";
            btnReport.Size = new Size(180, 40);
            btnReport.Location = new Point(40, 180);
            btnReport.Click += btnReport_Click;

            // FrmMain
            ClientSize = new Size(260, 260);
            Controls.Add(btnDrink);
            Controls.Add(btnTable);
            Controls.Add(btnOrder);
            Controls.Add(btnReport);
            Text = "Quản lý quán cà phê";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
        }
    }
}
