using System.Drawing;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    partial class FrmReport
    {
        private DataGridView dgvReport;
        private Button btnView;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Label lblFrom;
        private Label lblTo;

        private void InitializeComponent()
        {
            dgvReport = new DataGridView();
            btnView = new Button();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            lblFrom = new Label();
            lblTo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // dgvReport
            // 
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeight = 34;
            dgvReport.Location = new Point(12, 50);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 62;
            dgvReport.Size = new Size(560, 300);
            dgvReport.TabIndex = 5;
            // 
            // btnView
            // 
            btnView.Location = new Point(608, 125);
            btnView.Name = "btnView";
            btnView.Size = new Size(159, 110);
            btnView.TabIndex = 4;
            btnView.Text = "Xem báo cáo";
            btnView.Click += btnView_Click;
            // 
            // dtFrom
            // 
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(130, 15);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(200, 31);
            dtFrom.TabIndex = 1;
            // 
            // dtTo
            // 
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(442, 15);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(200, 31);
            dtTo.TabIndex = 3;
            // 
            // lblFrom
            // 
            lblFrom.Location = new Point(24, 13);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(100, 33);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ ngày";
            // 
            // lblTo
            // 
            lblTo.Location = new Point(336, 13);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(100, 34);
            lblTo.TabIndex = 2;
            lblTo.Text = "Đến ngày";
            // 
            // FrmReport
            // 
            ClientSize = new Size(794, 370);
            Controls.Add(lblFrom);
            Controls.Add(dtFrom);
            Controls.Add(lblTo);
            Controls.Add(dtTo);
            Controls.Add(btnView);
            Controls.Add(dgvReport);
            Name = "FrmReport";
            Text = "Báo cáo doanh thu theo ca";
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }
    }
}
