using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class ScholarshipListForm : Form
    {
        private TextBox txtSearch;
        private RoundedButton btnSearch;
        private DataGridView dgvScholarships;
        private RoundedButton btnBack;

        public ScholarshipListForm()
        {
            InitializeCustomUI();
            ApplyTheme();
            LoadScholarships("");
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Scholarships Portal";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "SCHOLARSHIPS DIRECTORY";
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
            lblSearch.Text = "Search by Title or Provider:";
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

            // GridView
            dgvScholarships = new DataGridView();
            dgvScholarships.Location = new Point(leftMargin, currentY);
            dgvScholarships.Size = new Size(this.ClientSize.Width - (leftMargin * 2), this.ClientSize.Height - currentY - 100);
            dgvScholarships.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            // Apply Grid Style
            dgvScholarships.BackgroundColor = Color.White;
            dgvScholarships.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dgvScholarships.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvScholarships.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvScholarships.EnableHeadersVisualStyles = false;
            dgvScholarships.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvScholarships.RowTemplate.Height = 28;
            dgvScholarships.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FDF8E1"); // Light cream
            dgvScholarships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScholarships.AllowUserToAddRows = false;
            dgvScholarships.ReadOnly = true;
            dgvScholarships.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(dgvScholarships);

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
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void LoadScholarships(string searchTerm)
        {
            List<Scholarship> scholarships = DataAccess.SearchScholarships(searchTerm);
            dgvScholarships.DataSource = scholarships;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadScholarships(txtSearch.Text);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
