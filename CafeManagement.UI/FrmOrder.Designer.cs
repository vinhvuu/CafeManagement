namespace CafeManagement.UI
{
    partial class FrmOrder
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cboTable;
        private DataGridView dgvDrink;
        private DataGridView dgvOrder;
        private NumericUpDown numQty;
        private Button btnAdd;
        private Button btnPay;
        private Label lblTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cboTable = new ComboBox();
            dgvDrink = new DataGridView();
            dgvOrder = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            numQty = new NumericUpDown();
            btnAdd = new Button();
            btnPay = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDrink).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            SuspendLayout();
            // 
            // cboTable
            // 
            cboTable.Location = new Point(20, 20);
            cboTable.Name = "cboTable";
            cboTable.Size = new Size(120, 33);
            cboTable.TabIndex = 0;
            // 
            // dgvDrink
            // 
            dgvDrink.ColumnHeadersHeight = 34;
            dgvDrink.Location = new Point(20, 60);
            dgvDrink.Name = "dgvDrink";
            dgvDrink.RowHeadersWidth = 62;
            dgvDrink.Size = new Size(350, 150);
            dgvDrink.TabIndex = 1;
            // 
            // dgvOrder
            // 
            dgvOrder.ColumnHeadersHeight = 34;
            dgvOrder.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvOrder.Location = new Point(400, 60);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.RowHeadersWidth = 62;
            dgvOrder.Size = new Size(350, 150);
            dgvOrder.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Đồ uống";
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 150;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "SL";
            dataGridViewTextBoxColumn2.MinimumWidth = 8;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Giá";
            dataGridViewTextBoxColumn3.MinimumWidth = 8;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 150;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Thành tiền";
            dataGridViewTextBoxColumn4.MinimumWidth = 8;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 150;
            // 
            // numQty
            // 
            numQty.Location = new Point(20, 230);
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(120, 31);
            numQty.TabIndex = 3;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(155, 230);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 31);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm món";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(520, 230);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(134, 63);
            btnPay.TabIndex = 5;
            btnPay.Text = "Thanh toán";
            btnPay.Click += btnPay_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(308, 246);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(194, 32);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Tổng tiền: 0";
            lblTotal.Click += lblTotal_Click;
            // 
            // FrmOrder
            // 
            ClientSize = new Size(780, 320);
            Controls.Add(cboTable);
            Controls.Add(dgvDrink);
            Controls.Add(dgvOrder);
            Controls.Add(numQty);
            Controls.Add(btnAdd);
            Controls.Add(btnPay);
            Controls.Add(lblTotal);
            Name = "FrmOrder";
            Text = "Gọi món & Thanh toán";
            Load += FrmOrder_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDrink).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ResumeLayout(false);
        }
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
