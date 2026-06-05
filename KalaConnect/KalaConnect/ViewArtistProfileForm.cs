using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class ViewArtistProfileForm : Form
    {
        private TextBox txtSearch;
        private RoundedButton btnSearch;
        private DataGridView dgvArtists;
        private RoundedButton btnBack;
        private RoundedButton btnFundraisers;

        public ViewArtistProfileForm()
        {
            InitializeCustomUI();
            ApplyTheme();
            LoadArtists("");
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Artist Directory";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "ARTIST DIRECTORY";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            int leftMargin = 40;
            int currentY = 100;

            // Search Filter
            Label lblSearch = new Label();
            lblSearch.Text = "Search Artist name or bio:";
            lblSearch.Location = new Point(leftMargin, currentY + 5);
            lblSearch.Font = new Font("Segoe UI", 10);
            lblSearch.AutoSize = true;
            this.Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(leftMargin + 220, currentY);
            txtSearch.Width = 300;
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Height = 30;
            this.Controls.Add(txtSearch);

            btnSearch = new RoundedButton();
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(100, 30);
            btnSearch.Location = new Point(leftMargin + 540, currentY);
            btnSearch.BackColor = Theme.Accent;
            btnSearch.ForeColor = Color.White;
            btnSearch.Click += BtnSearch_Click;
            this.Controls.Add(btnSearch);

            currentY += 50;

            Label lblHint = new Label();
            lblHint.Text = "Note: Double-click an artist's row to view their full profile and photo.";
            lblHint.Location = new Point(leftMargin, currentY);
            lblHint.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblHint.ForeColor = Color.Gray;
            lblHint.AutoSize = true;
            this.Controls.Add(lblHint);

            currentY += 25;

            // GridView
            dgvArtists = new DataGridView();
            dgvArtists.Location = new Point(leftMargin, currentY);
            dgvArtists.Size = new Size(this.ClientSize.Width - (leftMargin * 2), this.ClientSize.Height - currentY - 100);
            dgvArtists.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            // Apply Grid Style
            dgvArtists.BackgroundColor = Color.White;
            dgvArtists.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dgvArtists.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvArtists.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvArtists.EnableHeadersVisualStyles = false;
            dgvArtists.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvArtists.RowTemplate.Height = 28;
            dgvArtists.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FDF8E1"); // Light cream
            dgvArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArtists.AllowUserToAddRows = false;
            dgvArtists.ReadOnly = true;
            dgvArtists.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArtists.CellDoubleClick += DgvArtists_CellDoubleClick;

            this.Controls.Add(dgvArtists);

            // Back Button
            btnBack = new RoundedButton();
            btnBack.Text = "Back";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            // Fundraisers Button
            btnFundraisers = new RoundedButton();
            btnFundraisers.Text = "Fundraisers";
            btnFundraisers.Size = new Size(130, 40);
            btnFundraisers.Location = new Point(leftMargin + 150, this.ClientSize.Height - 70);
            btnFundraisers.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFundraisers.BackColor = Theme.Primary;
            btnFundraisers.ForeColor = Color.White;
            btnFundraisers.Click += (s, e) => { new ViewCampaignForm().ShowDialog(); };
            this.Controls.Add(btnFundraisers);
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void LoadArtists(string searchTerm)
        {
            List<ArtistDisplay> artists = DataAccess.SearchArtists(searchTerm);
            dgvArtists.DataSource = artists;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadArtists(txtSearch.Text);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvArtists_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int artistID = (int)dgvArtists.Rows[e.RowIndex].Cells["ArtistID"].Value;
                string artistName = dgvArtists.Rows[e.RowIndex].Cells["ArtistName"].Value.ToString();

                ViewSingleArtistForm singleProfile = new ViewSingleArtistForm(artistID, artistName);
                singleProfile.ShowDialog();
            }
        }
    }
}
