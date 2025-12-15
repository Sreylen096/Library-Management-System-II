using System;
using System.Windows.Forms;
using ProjectLibrary.Services;

namespace ProjectLibrary.Forms.Login
{
    public partial class FormLogin : Form
    {
        private UserService _userService = new UserService();
        public FrmMain formMain { get; set; } = null;
        public FormLogin()
        {
            InitializeComponent();
            Helper.AttachNavigationEvents(this);
        }
        private void ptbHide_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
            ptbHide.Visible = false;
            ptbShow.Visible = true;
        }

        private void ptbShow_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
            ptbHide.Visible = true;
            ptbShow.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;


            if (_userService.ValidateUser(username, password))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please Input valid username or password.", "Error Validate User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Clear();
                txtPassword.Clear();
                return;
            }
        }
        private void FormLogin_Load(object sender, EventArgs e)
        {
            ActiveControl = btnLogin;
            txtUsername.Focus();
            this.FormClosing += LoginForm_FormClosing;

        }
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK && formMain != null)
            {
                formMain.Close();
            }
        }
        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            btnLogin.Enabled = !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                                !string.IsNullOrWhiteSpace(txtPassword.Text);
        }

    }
}
