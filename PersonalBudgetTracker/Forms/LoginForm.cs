using System;
using System.Drawing;
using System.Windows.Forms;
using PersonalBudgetTracker.Data;

namespace PersonalBudgetTracker.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUser, txtPass;
        private Button btnLogin;
        private ErrorProvider errorProvider = new ErrorProvider();
        private UserRepository userRepo = new UserRepository();

        public LoginForm()
        {
            Text = "Budget Tracker - Login";
            Size = new Size(360, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblUser = new Label { Text = "Username *", Location = new Point(30, 30), AutoSize = true };
            txtUser = new TextBox { Location = new Point(120, 27), Width = 180, BackColor = Color.LightYellow, Text = "admin" };

            Label lblPass = new Label { Text = "Password *", Location = new Point(30, 75), AutoSize = true };
            txtPass = new TextBox { Location = new Point(120, 72), Width = 180, PasswordChar = '*', BackColor = Color.LightYellow, Text = "password123" };

            btnLogin = new Button { Text = "Login", Location = new Point(120, 120), Width = 100, Height = 30 };
            btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                errorProvider.SetError(txtUser, "Username is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                errorProvider.SetError(txtPass, "Password is required.");
                return;
            }

            try
            {
                if (userRepo.ValidateUser(txtUser.Text.Trim(), txtPass.Text))
                {
                    Hide();
                    DashboardForm dashboard = new DashboardForm();
                    dashboard.FormClosed += (s, args) => Close();
                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
