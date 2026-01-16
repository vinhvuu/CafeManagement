namespace CafeManagement.UI
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.Location = new Point(136, 30);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(215, 31);
            txtUser.TabIndex = 1;
            txtUser.TextChanged += txtUser_TextChanged;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(136, 67);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(215, 31);
            txtPass.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(181, 120);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(114, 52);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.Location = new Point(30, 30);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.Location = new Point(30, 70);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Password";
            // 
            // FrmLogin
            // 
            ClientSize = new Size(376, 337);
            Controls.Add(label1);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Name = "FrmLogin";
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
