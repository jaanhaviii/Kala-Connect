using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class UserDashboardForm : Form
    {
        private DataGridView dgvEvents;
        private RoundedButton btnFundraisers;
        private RoundedButton btnArtists;
        private RoundedButton btnLogout;

        public UserDashboardForm()
        {
            InitializeCustomUI();
            ApplyTheme();
            LoadEvents();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "User Dashboard - KalaConnect";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = $"WELCOME, {Session.Role.ToUpper()}";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            int leftMargin = 40;
            int currentY = 100;

            // Events Title
            Label lblEvents = new Label();
            lblEvents.Text = "Upcoming Events Context";
            lblEvents.Location = new Point(leftMargin, currentY);
            lblEvents.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblEvents.ForeColor = Theme.Primary;
            lblEvents.AutoSize = true;
            this.Controls.Add(lblEvents);

            currentY += 30;

            // GridView for Events Container
            dgvEvents = new DataGridView();
            dgvEvents.Location = new Point(leftMargin, currentY);
            dgvEvents.Size = new Size(this.ClientSize.Width - (leftMargin * 2), this.ClientSize.Height - currentY - 120);
            dgvEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            // Apply Grid Style
            dgvEvents.BackgroundColor = Color.White;
            dgvEvents.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dgvEvents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvEvents.EnableHeadersVisualStyles = false;
            dgvEvents.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvEvents.RowTemplate.Height = 28;
            dgvEvents.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FDF8E1");
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.ReadOnly = true;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(dgvEvents);

            // Action Buttons
            int btnY = this.ClientSize.Height - 80;

            btnLogout = new RoundedButton();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.Location = new Point(leftMargin, btnY);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Theme.Danger;
            btnLogout.ForeColor = Color.White;
            btnLogout.Click += BtnLogout_Click;
            this.Controls.Add(btnLogout);

            btnArtists = new RoundedButton();
            btnArtists.Text = "View Artists";
            btnArtists.Size = new Size(150, 40);
            btnArtists.Location = new Point(this.ClientSize.Width - 360, btnY);
            btnArtists.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnArtists.BackColor = Theme.Primary;
            btnArtists.ForeColor = Color.White;
            btnArtists.Click += BtnArtists_Click;
            this.Controls.Add(btnArtists);

            btnFundraisers = new RoundedButton();
            btnFundraisers.Text = "Fundraisers";
            btnFundraisers.Size = new Size(150, 40);
            btnFundraisers.Location = new Point(this.ClientSize.Width - 190, btnY);
            btnFundraisers.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnFundraisers.BackColor = Theme.Accent;
            btnFundraisers.ForeColor = Color.White;
            btnFundraisers.Click += BtnFundraisers_Click;
            this.Controls.Add(btnFundraisers);
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void LoadEvents()
        {
            List<EventDisplay> events = DataAccess.SearchEvents("");
            dgvEvents.DataSource = events;
        }

        private void BtnFundraisers_Click(object sender, EventArgs e)
        {
            ViewCampaignForm vcf = new ViewCampaignForm();
            vcf.ShowDialog();
        }

        private void BtnArtists_Click(object sender, EventArgs e)
        {
            ViewArtistProfileForm vapf = new ViewArtistProfileForm();
            vapf.ShowDialog();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Session.LoggedInUserID = 0;
            Session.Role = null;
            this.Hide();
            RoleSelectionForm rsForm = new RoleSelectionForm();
            rsForm.ShowDialog();
            this.Close();
        }
    }
}
