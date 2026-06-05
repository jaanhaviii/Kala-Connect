using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class LoginForm : Form
    {
        private string UserRole;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private RoundedButton btnLogin;
        private RoundedButton btnRegister;
        private RoundedButton btnBack;

        public LoginForm(string role)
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
            this.Text = $"{UserRole} Login";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = $"{UserRole.ToUpper()} LOGIN";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            // Container
            Panel pnlCenter = new Panel();
            pnlCenter.Size = new Size(400, 300);
            pnlCenter.Location = new Point((this.ClientSize.Width - pnlCenter.Width) / 2, 
                                           ((this.ClientSize.Height - 70 - pnlCenter.Height) / 2) + 70);
            this.Controls.Add(pnlCenter);

            int currentY = 20;

            // Email
            Label lblUser = CreateLabel("Email Address", 0, currentY);
            pnlCenter.Controls.Add(lblUser);
            currentY += lblUser.Height + 5;

            txtEmail = CreateTextBox(0, currentY, 400, false);
            pnlCenter.Controls.Add(txtEmail);
            currentY += txtEmail.Height + 20;

            // Password
            Label lblPass = CreateLabel("Password", 0, currentY);
            pnlCenter.Controls.Add(lblPass);
            currentY += lblPass.Height + 5;

            txtPassword = CreateTextBox(0, currentY, 400, false);
            txtPassword.PasswordChar = '*';
            pnlCenter.Controls.Add(txtPassword);
            currentY += txtPassword.Height + 30;

            // Login Button
            btnLogin = new RoundedButton();
            btnLogin.Text = "Login";
            btnLogin.Size = new Size(400, 40);
            btnLogin.Location = new Point(0, currentY);
            btnLogin.BackColor = Theme.Accent;
            btnLogin.ForeColor = Color.White;
            btnLogin.Click += BtnLogin_Click;
            pnlCenter.Controls.Add(btnLogin);
            currentY += 50;

            // Register Link Button
            btnRegister = new RoundedButton();
            btnRegister.Text = "Don't have an account? Register";
            btnRegister.Size = new Size(400, 40);
            btnRegister.Location = new Point(0, currentY);
            btnRegister.BackColor = Theme.Primary;
            btnRegister.ForeColor = Color.White;
            btnRegister.Click += BtnRegister_Click;
            pnlCenter.Controls.Add(btnRegister);

            // Navigation Rule: Back Bottom-Left
            btnBack = new RoundedButton();
            btnBack.Text = "Back";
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

        private TextBox CreateTextBox(int x, int y, int width, bool multiline)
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
            RoleSelectionForm rsForm = new RoleSelectionForm();
            rsForm.ShowDialog();
            this.Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterForm regForm = new RegisterForm(UserRole);
            regForm.ShowDialog();
            this.Close();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User user = DataAccess.AuthenticateUser(txtEmail.Text, txtPassword.Text, UserRole);
            
            if (user != null)
            {
                Session.LoggedInUserID = user.UserID;
                Session.Role = user.Role;
                MessageBox.Show($"Login Successful! Welcome {user.FullName}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.Hide();

                if (UserRole == "Admin")
                {
                    // Admin gets access to Reports and Scholarships
                    ReportsForm rf = new ReportsForm();
                    rf.ShowDialog();
                }
                else if (UserRole == "Artist")
                {
                    ArtistProfileForm apf = new ArtistProfileForm();
                    apf.ShowDialog();
                }
                else if (UserRole == "Organizer")
                {
                    OrganizerProfileForm opf = new OrganizerProfileForm();
                    opf.ShowDialog();
                }
                else
                {
                    UserDashboardForm udf = new UserDashboardForm();
                    udf.ShowDialog();
                }
                
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid credentials or role mismatch. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
