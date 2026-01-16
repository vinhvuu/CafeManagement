using System.Drawing;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    partial class FrmTable
    {
        private DataGridView dgvTable;
        private Button btnUpdateStatus;
        private CheckBox chkServing;

        private void InitializeComponent()
        {
            dgvTable = new DataGridView();
            btnUpdateStatus = new Button();
            chkServing = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dgvTable).BeginInit();
            SuspendLayout();
            // 
            // dgvTable
            // 
            dgvTable.ColumnHeadersHeight = 34;
            dgvTable.Location = new Point(12, 12);
            dgvTable.Name = "dgvTable";
            dgvTable.ReadOnly = true;
            dgvTable.RowHeadersWidth = 62;
            dgvTable.Size = new Size(550, 200);
            dgvTable.TabIndex = 0;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(122, 225);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(196, 61);
            btnUpdateStatus.TabIndex = 2;
            btnUpdateStatus.Text = "Cập nhật trạng thái";
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // chkServing
            // 
            chkServing.Location = new Point(12, 225);
            chkServing.Name = "chkServing";
            chkServing.Size = new Size(104, 61);
            chkServing.TabIndex = 1;
            chkServing.Text = "Đang phục vụ";
            // 
            // FrmTable
            // 
            ClientSize = new Size(574, 325);
            Controls.Add(dgvTable);
            Controls.Add(chkServing);
            Controls.Add(btnUpdateStatus);
            Name = "FrmTable";
            Text = "Quản lý bàn";
            Load += FrmTable_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTable).EndInit();
            ResumeLayout(false);
        }
    }
}
