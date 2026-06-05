using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class DonateForm : Form
    {
        private int _campaignId;
        private TextBox txtAmount;
        private RoundedButton btnDonate;
        private RoundedButton btnCancel;

        public DonateForm(int campaignId)
        {
            _campaignId = campaignId;
            InitializeComponent();
            InitializeCustomUI();
        }

        private void InitializeComponent()
        {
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
            this.Text = "Donate";

            // 2. HEADER PANEL (Stays at the top)
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "DONATE";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            // 3. LAYOUT CONSTANTS
            int currentY = 120; // 70px header + margin
            int leftMargin = 40;
            int spacingBelowLabel = 5;
            int sectionSpacing = 30;
            int fullWidth = this.ClientSize.Width - (leftMargin * 2);

            // Info Label
            Label lblInfo = new Label();
            lblInfo.Text = $"Donating to Campaign ID: {_campaignId}";
            lblInfo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblInfo.ForeColor = Theme.Primary;
            lblInfo.Location = new Point(leftMargin, currentY);
            lblInfo.AutoSize = true;
            this.Controls.Add(lblInfo);

            currentY += lblInfo.PreferredHeight + sectionSpacing;

            // Amount
            Label lblAmount = new Label();
            lblAmount.Text = "Donation Amount (₹)";
            lblAmount.Location = new Point(leftMargin, currentY);
            lblAmount.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblAmount.ForeColor = Theme.Primary;
            lblAmount.AutoSize = true;
            this.Controls.Add(lblAmount);

            currentY += lblAmount.PreferredHeight + spacingBelowLabel;

            txtAmount = new TextBox();
            txtAmount.Location = new Point(leftMargin, currentY);
            txtAmount.Width = fullWidth;
            txtAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAmount.Font = new Font("Segoe UI", 10);
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.AutoSize = false;
            txtAmount.Height = 35;
            this.Controls.Add(txtAmount);

            // Buttons (Anchored to Bottom)
            btnCancel = new RoundedButton();
            btnCancel.Text = "Cancel";
            btnCancel.Width = 130;
            btnCancel.Height = 40;
            btnCancel.BackColor = Theme.Primary;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancel.Click += BtnCancel_Click;

            btnDonate = new RoundedButton();
            btnDonate.Text = "Donate Now";
            btnDonate.Width = 130;
            btnDonate.Height = 40;
            btnDonate.BackColor = Theme.Accent; // Primary action
            btnDonate.ForeColor = Color.White;
            btnDonate.Location = new Point(this.ClientSize.Width - 130 - leftMargin, this.ClientSize.Height - 70);
            btnDonate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDonate.Click += BtnDonate_Click;

            this.Controls.Add(btnCancel);
            this.Controls.Add(btnDonate);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnDonate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid donation amount greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Donation donation = new Donation
                {
                    CampaignID = _campaignId,
                    DonorUserID = 1, // Using dummy user id
                    Amount = amount,
                    DonationDate = DateTime.Now
                };

                DataAccess.AddDonation(donation);
                MessageBox.Show("Thank you for your donation!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing donation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
