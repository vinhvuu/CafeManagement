using CafeManagement.BLL;
using CafeManagement.Entities;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    public partial class FrmTable : Form
    {
        private readonly TableBLL tableBLL = new TableBLL();

        public FrmTable()
        {
            InitializeComponent();
        }

        private async void FrmTable_Load(object sender, EventArgs e)
        {
            await LoadTables();
        }

        private async Task LoadTables()
        {
            dgvTable.DataSource = await tableBLL.GetAllAsync();
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvTable.CurrentRow == null) return;

            int tableId = (int)dgvTable.CurrentRow.Cells["TableId"].Value;
            string status = chkServing.Checked ? "Đang phục vụ" : "Trống";

            await tableBLL.UpdateStatusAsync(tableId, status);
            await LoadTables();
        }
    }
}
