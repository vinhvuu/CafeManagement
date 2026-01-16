using CafeManagement.BLL;
using System;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    public partial class FrmReport : Form
    {
        private readonly ReportBLL reportBLL = new ReportBLL();

        public FrmReport()
        {
            InitializeComponent();
        }

        private async void btnView_Click(object sender, EventArgs e)
        {
            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date.AddDays(1).AddSeconds(-1);

            dgvReport.DataSource =
                await reportBLL.GetRevenueAsync(from, to);
        }
    }
}
