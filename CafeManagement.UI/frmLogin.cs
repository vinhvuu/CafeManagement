using CafeManagement.BLL;

namespace CafeManagement.UI
{
    public partial class FrmLogin : Form
    {
        private UserBLL userBLL = new UserBLL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var user = await userBLL.Login(txtUser.Text, txtPass.Text);
            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                return;
            }

            FrmMain frm = new FrmMain(user.Role);
            frm.Show();
            this.Hide();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
