using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class ReportsForm : Form
    {
        private Label lblTotalArtists;
        private Label lblTotalEvents;
        private Label lblTotalFunds;
        private Label lblActiveCampaigns;
        private RoundedButton btnRefresh;
        private RoundedButton btnBack;
        private RoundedButton btnLogout;

        public ReportsForm()
        {
            InitializeCustomUI();
            ApplyTheme();
            LoadStatistics();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Analytics Dashboard";

            // Header Panel
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "REPORTS & ANALYTICS";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            int startX = 40;
            int startY = 120;
            int cardWidth = 400;
            int cardHeight = 150;
            int gapX = 30;
            int gapY = 30;

            // Panel 1: Total Artists
            Panel pnlArtists = CreateStatCard("Total Artists Registered", out lblTotalArtists, startX, startY, cardWidth, cardHeight, Theme.Primary);
            this.Controls.Add(pnlArtists);

            // Panel 2: Total Events
            Panel pnlEvents = CreateStatCard("Total Events Created", out lblTotalEvents, startX + cardWidth + gapX, startY, cardWidth, cardHeight, ColorTranslator.FromHtml("#4A7C59"));
            this.Controls.Add(pnlEvents);

            // Panel 3: Total Funds
            Panel pnlFunds = CreateStatCard("Total Funds Raised (₹)", out lblTotalFunds, startX, startY + cardHeight + gapY, cardWidth, cardHeight, Theme.Accent);
            this.Controls.Add(pnlFunds);

            // Panel 4: Active Campaigns
            Panel pnlCampaigns = CreateStatCard("Active Campaigns", out lblActiveCampaigns, startX + cardWidth + gapX, startY + cardHeight + gapY, cardWidth, cardHeight, Theme.Danger);
            this.Controls.Add(pnlCampaigns);

            // BUTTONS
            btnBack = new RoundedButton();
            btnBack.Text = "Back";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(startX, this.ClientSize.Height - 70);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            btnLogout = new RoundedButton();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.Location = new Point(startX + 150, this.ClientSize.Height - 70);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Theme.Danger;
            btnLogout.ForeColor = Color.White;
            btnLogout.Click += BtnLogout_Click;
            this.Controls.Add(btnLogout);

            btnRefresh = new RoundedButton();
            btnRefresh.Text = "Refresh Data";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.Location = new Point(this.ClientSize.Width - 150 - startX, this.ClientSize.Height - 70);
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRefresh.BackColor = Theme.Accent;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);
        }

        private Panel CreateStatCard(string title, out Label valueLabel, int x, int y, int width, int height, Color bgColor)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = bgColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label
            {
                Text = title.ToUpper(),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 10, 0, 0)
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            return card;
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void LoadStatistics()
        {
            DashboardStats stats = DataAccess.GetDashboardStats();
            lblTotalArtists.Text = stats.TotalArtists.ToString();
            lblTotalEvents.Text = stats.TotalEvents.ToString();
            lblTotalFunds.Text = stats.TotalFunds.ToString("N0"); // format as number with commas
            lblActiveCampaigns.Text = stats.ActiveCampaigns.ToString();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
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
