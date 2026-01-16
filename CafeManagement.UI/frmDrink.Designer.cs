namespace CafeManagement.UI
{
    partial class FrmDrink
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvDrink;
        private TextBox txtName;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvDrink = new DataGridView();
            txtName = new TextBox();
            txtCategory = new TextBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDrink).BeginInit();
            SuspendLayout();
            // 
            // dgvDrink
            // 
            dgvDrink.ColumnHeadersHeight = 34;
            dgvDrink.Location = new Point(20, 20);
            dgvDrink.Name = "dgvDrink";
            dgvDrink.RowHeadersWidth = 62;
            dgvDrink.Size = new Size(614, 150);
            dgvDrink.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 190);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Tên đồ uống";
            txtName.Size = new Size(134, 31);
            txtName.TabIndex = 1;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(199, 190);
            txtCategory.Name = "txtCategory";
            txtCategory.PlaceholderText = "Loại";
            txtCategory.Size = new Size(134, 31);
            txtCategory.TabIndex = 2;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(382, 190);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "Giá";
            txtPrice.Size = new Size(120, 31);
            txtPrice.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(214, 227);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 45);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;
            // 
            // FrmDrink
            // 
            ClientSize = new Size(646, 300);
            Controls.Add(dgvDrink);
            Controls.Add(txtName);
            Controls.Add(txtCategory);
            Controls.Add(txtPrice);
            Controls.Add(btnAdd);
            Name = "FrmDrink";
            Text = "Quản lý đồ uống";
            Load += FrmDrink_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDrink).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
