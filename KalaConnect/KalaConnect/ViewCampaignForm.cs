using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace KalaConnect
{
    public class ViewCampaignForm : Form
    {
        private DataGridView dgvCampaigns;
        private ProgressBar pbCampaignProgress;
        private Label lblProgressText;
        private RoundedButton btnDonate;
        private RoundedButton btnCreate;
        private RoundedButton btnClose;

        public ViewCampaignForm()
        {
            InitializeComponent();
            InitializeCustomUI();
            LoadCampaigns();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // ViewCampaignForm
            // 
            ClientSize = new Size(282, 253);
            Name = "ViewCampaignForm";
            Load += ViewCampaignForm_Load;
            ResumeLayout(false);
        }

        private void InitializeCustomUI()
        {
            // 1. FORM SIZE & RESIZING RULES
            this.Size = new Size(1000, 700); // Starting size
            this.MinimumSize = new Size(700, 550); // Prevents UI breaking when made too small
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable; // Allows expansion
            this.MaximizeBox = true;
            this.BackColor = Theme.Background;
            this.Text = "View Campaigns";

            // 2. HEADER PANEL (Stays at the top)
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "FUNDRAISER CAMPAIGNS";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            // 3. LAYOUT CONSTANTS
            int currentY = 100;
            int leftMargin = 40;
            int spacingBelowLabel = 5;
            int sectionSpacing = 25;
            int fullWidth = this.ClientSize.Width - (leftMargin * 2);

            // GridView
            dgvCampaigns = new DataGridView();
            dgvCampaigns.Location = new Point(leftMargin, currentY);
            // Leave space at bottom for progress bar (say 180px)
            dgvCampaigns.Size = new Size(fullWidth, this.ClientSize.Height - currentY - 180);
            dgvCampaigns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCampaigns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCampaigns.BackgroundColor = Color.White;
            dgvCampaigns.Font = new Font("Segoe UI", 10);
            dgvCampaigns.RowTemplate.Height = 28;
            dgvCampaigns.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFF8D6");
            dgvCampaigns.EnableHeadersVisualStyles = false;
            dgvCampaigns.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dgvCampaigns.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCampaigns.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCampaigns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCampaigns.MultiSelect = false;
            dgvCampaigns.AllowUserToAddRows = false;
            dgvCampaigns.AllowUserToDeleteRows = false;
            dgvCampaigns.ReadOnly = true;
            dgvCampaigns.SelectionChanged += DgvCampaigns_SelectionChanged;

            this.Controls.Add(dgvCampaigns);

            // Bottom elements (anchored to bottom)
            int bottomY = this.ClientSize.Height - 160;
            
            Label lblProgressTitle = new Label();
            lblProgressTitle.Text = "Campaign Progress:";
            lblProgressTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblProgressTitle.ForeColor = Theme.Primary;
            lblProgressTitle.Location = new Point(leftMargin, bottomY);
            lblProgressTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblProgressTitle.AutoSize = true;
            this.Controls.Add(lblProgressTitle);

            bottomY += lblProgressTitle.PreferredHeight + 10;

            pbCampaignProgress = new ProgressBar();
            pbCampaignProgress.Location = new Point(leftMargin, bottomY);
            pbCampaignProgress.Size = new Size(fullWidth - 100, 30);
            pbCampaignProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbCampaignProgress.Style = ProgressBarStyle.Continuous;
            this.Controls.Add(pbCampaignProgress);

            lblProgressText = new Label();
            lblProgressText.Location = new Point(pbCampaignProgress.Right + 20, bottomY + 5);
            lblProgressText.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblProgressText.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblProgressText.ForeColor = Theme.Primary;
            lblProgressText.AutoSize = true;
            lblProgressText.Text = "0%";
            this.Controls.Add(lblProgressText);

            // Buttons
            bottomY += pbCampaignProgress.Height + 20;

            btnClose = new RoundedButton();
            btnClose.Text = "Back";
            btnClose.Width = 130;
            btnClose.Height = 40;
            btnClose.BackColor = Theme.Primary;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(leftMargin, bottomY);
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClose.Click += BtnClose_Click;

            btnDonate = new RoundedButton();
            btnDonate.Text = "Donate";
            btnDonate.Width = 130;
            btnDonate.Height = 40;
            btnDonate.BackColor = Theme.Accent;
            btnDonate.ForeColor = Color.White;
            btnDonate.Location = new Point(this.ClientSize.Width - 130 - leftMargin, bottomY);
            btnDonate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDonate.Click += BtnDonate_Click;

            btnCreate = new RoundedButton();
            btnCreate.Text = "Create New";
            btnCreate.Width = 130;
            btnCreate.Height = 40;
            btnCreate.BackColor = Theme.Primary;
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(btnDonate.Left - 150, bottomY);
            btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCreate.Click += BtnCreate_Click;

            this.Controls.Add(btnClose);
            this.Controls.Add(btnCreate);
            this.Controls.Add(btnDonate);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadCampaigns()
        {
            try
            {
                List<Campaign> campaigns = DataAccess.GetAllCampaigns();
                dgvCampaigns.DataSource = campaigns;

                if (dgvCampaigns.Columns.Contains("Description"))
                    dgvCampaigns.Columns["Description"].Visible = false;
                if (dgvCampaigns.Columns.Contains("CreatedByUserID"))
                    dgvCampaigns.Columns["CreatedByUserID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading campaigns: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCampaigns_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCampaigns.SelectedRows.Count > 0)
            {
                var row = dgvCampaigns.SelectedRows[0];
                decimal current = Convert.ToDecimal(row.Cells["CurrentAmount"].Value);
                decimal target = Convert.ToDecimal(row.Cells["TargetAmount"].Value);
                string status = row.Cells["Status"].Value.ToString();

                if (target > 0)
                {
                    int percentage = (int)((current / target) * 100);
                    if (percentage > 100) percentage = 100;
                    pbCampaignProgress.Value = percentage;
                    lblProgressText.Text = $"{percentage}% Raised";
                }
                else
                {
                    pbCampaignProgress.Value = 0;
                    lblProgressText.Text = "0%";
                }

                btnDonate.Enabled = status == "Active";
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            CreateCampaignForm createForm = new CreateCampaignForm();
            createForm.ShowDialog();
            LoadCampaigns();
        }

        private void BtnDonate_Click(object sender, EventArgs e)
        {
            if (dgvCampaigns.SelectedRows.Count > 0)
            {
                int campaignId = Convert.ToInt32(dgvCampaigns.SelectedRows[0].Cells["CampaignID"].Value);
                DonateForm donateForm = new DonateForm(campaignId);
                donateForm.ShowDialog();
                LoadCampaigns();
            }
            else
            {
                MessageBox.Show("Please select a campaign to donate to.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ViewCampaignForm_Load(object sender, EventArgs e)
        {

        }
    }
}
