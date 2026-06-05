using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class RegisterForm : Form
    {
        private string UserRole;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtRoleDisplay;
        private RoundedButton btnRegister;
        private RoundedButton btnBack;

        public RegisterForm(string role)
        {
            UserRole = role;
            InitializeCustomUI();
            ApplyTheme();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = $"{UserRole} Registration";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = $"{UserRole.ToUpper()} REGISTRATION";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            // Container
            Panel pnlCenter = new Panel();
            pnlCenter.Size = new Size(400, 460);
            pnlCenter.Location = new Point((this.ClientSize.Width - pnlCenter.Width) / 2, 
                                           ((this.ClientSize.Height - 70 - pnlCenter.Height) / 2) + 70);
            this.Controls.Add(pnlCenter);

            int currentY = 20;

            // FullName
            Label lblFullName = CreateLabel("Full Name", 0, currentY);
            pnlCenter.Controls.Add(lblFullName);
            currentY += lblFullName.Height + 5;

            txtFullName = CreateTextBox(0, currentY, 400);
            pnlCenter.Controls.Add(txtFullName);
            currentY += txtFullName.Height + 20;

            // Email
            Label lblEmail = CreateLabel("Email Address", 0, currentY);
            pnlCenter.Controls.Add(lblEmail);
            currentY += lblEmail.Height + 5;

            txtEmail = CreateTextBox(0, currentY, 400);
            pnlCenter.Controls.Add(txtEmail);
            currentY += txtEmail.Height + 20;

            // Password
            Label lblPass = CreateLabel("Password", 0, currentY);
            pnlCenter.Controls.Add(lblPass);
            currentY += lblPass.Height + 5;

            txtPassword = CreateTextBox(0, currentY, 400);
            txtPassword.PasswordChar = '*';
            pnlCenter.Controls.Add(txtPassword);
            currentY += txtPassword.Height + 20;

            // Confirm Password
            Label lblConfirm = CreateLabel("Confirm Password", 0, currentY);
            pnlCenter.Controls.Add(lblConfirm);
            currentY += lblConfirm.Height + 5;

            txtConfirmPassword = CreateTextBox(0, currentY, 400);
            txtConfirmPassword.PasswordChar = '*';
            pnlCenter.Controls.Add(txtConfirmPassword);
            currentY += txtConfirmPassword.Height + 20;

            // Role Display (Read-only)
            Label lblRole = CreateLabel("Role", 0, currentY);
            pnlCenter.Controls.Add(lblRole);
            currentY += lblRole.Height + 5;

            txtRoleDisplay = CreateTextBox(0, currentY, 400);
            txtRoleDisplay.Text = UserRole;
            txtRoleDisplay.ReadOnly = true;
            txtRoleDisplay.BackColor = Color.LightGray;
            pnlCenter.Controls.Add(txtRoleDisplay);
            currentY += txtRoleDisplay.Height + 30;

            // Register Button
            btnRegister = new RoundedButton();
            btnRegister.Text = "Register";
            btnRegister.Size = new Size(400, 40);
            btnRegister.Location = new Point(0, currentY);
            btnRegister.BackColor = Theme.Accent;
            btnRegister.ForeColor = Color.White;
            btnRegister.Click += BtnRegister_Click;
            pnlCenter.Controls.Add(btnRegister);

            // Back Button
            btnBack = new RoundedButton();
            btnBack.Text = "Back to Login";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(40, this.ClientSize.Height - 70);
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Font = new Font("Segoe UI", 10);
            lbl.ForeColor = ColorTranslator.FromHtml("#333333");
            lbl.AutoSize = true;
            return lbl;
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Width = width;
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Height = 30;
            return txt;
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm(UserRole);
            loginForm.ShowDialog();
            this.Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || 
                string.IsNullOrWhiteSpace(txtEmail.Text) || 
                string.IsNullOrWhiteSpace(txtPassword.Text) || 
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User newUser = new User
            {
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                Password = txtPassword.Text,
                Role = UserRole
            };

            bool success = DataAccess.CreateUser(newUser);

            if (success)
            {
                MessageBox.Show("Registration successful! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                LoginForm loginForm = new LoginForm(UserRole);
                loginForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration failed. Username may already exist.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
