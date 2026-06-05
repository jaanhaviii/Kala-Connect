using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class RoleSelectionForm : Form
    {
        public RoleSelectionForm()
        {
            InitializeCustomUI();
            ApplyTheme();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Welcome to KalaConnect";

            // Header Panel
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "SELECT YOUR ROLE";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);

            this.Controls.Add(pnlHeader);

            // Container for buttons to center them
            Panel pnlCenter = new Panel();
            pnlCenter.Size = new Size(400, 350);
            // Center the panel dynamically
            pnlCenter.Location = new Point((this.ClientSize.Width - pnlCenter.Width) / 2, 
                                           ((this.ClientSize.Height - 70 - pnlCenter.Height) / 2) + 70);
            
            this.Controls.Add(pnlCenter);

            string[] roles = { "Admin", "Artist", "Organizer", "User" };
            int currentY = 0;

            foreach (string role in roles)
            {
                RoundedButton btnRole = new RoundedButton();
                btnRole.Text = role;
                btnRole.Size = new Size(400, 60);
                btnRole.Location = new Point(0, currentY);
                btnRole.BackColor = Theme.Primary;
                btnRole.ForeColor = Color.White;
                btnRole.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                btnRole.Tag = role; // Store role in Tag
                btnRole.Click += BtnRole_Click;

                pnlCenter.Controls.Add(btnRole);
                currentY += 80; // 60 height + 20 spacing
            }
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void BtnRole_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string selectedRole = btn.Tag.ToString();
                
                // Hide this form, open LoginForm, when LoginForm closes, close this form
                this.Hide();
                LoginForm loginForm = new LoginForm(selectedRole);
                loginForm.ShowDialog();
                this.Close();
            }
        }
    }
}
