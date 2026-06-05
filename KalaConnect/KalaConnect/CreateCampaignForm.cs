using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class CreateCampaignForm : Form
    {
        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtTargetAmount;
        private DateTimePicker dtpEndDate;
        private RoundedButton btnSave;
        private RoundedButton btnCancel;

        public CreateCampaignForm()
        {
            InitializeComponent();
            InitializeCustomUI();
            ApplyTheme();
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
            this.Text = "Create Campaign";

            // 2. HEADER PANEL (Stays at the top)
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "CREATE CAMPAIGN";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);

            this.Controls.Add(pnlHeader);

            // 3. LAYOUT CONSTANTS
            int currentY = 100; // 70px header + 30px top margin
            int leftMargin = 40;
            int spacingBelowLabel = 5;
            int sectionSpacing = 25;
            // Width is calculated based on current window width
            int fullWidth = this.ClientSize.Width - (leftMargin * 2);

            // 4. TITLE SECTION
            Label lblTitle = CreateSectionLabel("Campaign Title", leftMargin, currentY);
            this.Controls.Add(lblTitle);

            currentY += lblTitle.PreferredHeight + spacingBelowLabel;

            txtTitle = CreateTextBox(leftMargin, currentY, fullWidth, false);
            // Anchor ensures the textbox stretches when the window is expanded
            txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(txtTitle);

            currentY += txtTitle.Height + sectionSpacing;

            // 5. DESCRIPTION SECTION
            Label lblDesc = CreateSectionLabel("Description", leftMargin, currentY);
            this.Controls.Add(lblDesc);

            currentY += lblDesc.PreferredHeight + spacingBelowLabel;

            txtDescription = CreateTextBox(leftMargin, currentY, fullWidth, true);
            txtDescription.Height = 100;
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(txtDescription);

            currentY += txtDescription.Height + sectionSpacing;

            // 6. TARGET AMOUNT & END DATE (Side-by-Side)
            int colGap = 40;
            int halfWidth = (fullWidth - colGap) / 2;

            Label lblTarget = CreateSectionLabel("Target Amount (₹)", leftMargin, currentY);
            this.Controls.Add(lblTarget);

            Label lblEndDate = CreateSectionLabel("End Date", leftMargin + halfWidth + colGap, currentY);
            // Anchor to Top-Right so it moves when expanded
            lblEndDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(lblEndDate);

            currentY += lblTarget.PreferredHeight + spacingBelowLabel;

            txtTargetAmount = CreateTextBox(leftMargin, currentY, halfWidth, false);
            txtTargetAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.Controls.Add(txtTargetAmount);

            dtpEndDate = new DateTimePicker();
            dtpEndDate.Location = new Point(leftMargin + halfWidth + colGap, currentY);
            dtpEndDate.Width = halfWidth;
            dtpEndDate.Font = new Font("Segoe UI", 10);
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(dtpEndDate);

            // 7. BUTTONS (Anchored to Bottom)
            btnCancel = new RoundedButton();
            btnCancel.Text = "Cancel";
            btnCancel.Width = 130;
            btnCancel.Height = 40;
            btnCancel.BackColor = Theme.Primary;
            btnCancel.ForeColor = Color.White;
            // Anchor to Bottom-Left: Stays at the bottom corner regardless of height
            btnCancel.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancel.Click += BtnCancel_Click;

            btnSave = new RoundedButton();
            btnSave.Text = "Save";
            btnSave.Width = 130;
            btnSave.Height = 40;
            btnSave.BackColor = Theme.Accent;
            btnSave.ForeColor = Color.White;
            // Anchor to Bottom-Right: Moves with the right edge and bottom edge
            btnSave.Location = new Point(this.ClientSize.Width - 130 - leftMargin, this.ClientSize.Height - 70);
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Click += BtnSave_Click;

            this.Controls.Add(btnCancel);
            this.Controls.Add(btnSave);
        }

        private Label CreateSectionLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lbl.ForeColor = Theme.Primary;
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

            if (multiline)
            {
                txt.Multiline = true;
                txt.Height = 100;
            }
            else
            {
                txt.AutoSize = false;
                txt.Height = 30;
            }
            return txt;
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtTargetAmount.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTargetAmount.Text, out decimal targetAmount))
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Campaign newCampaign = new Campaign
                {
                    CreatedByUserID = 1,
                    Title = txtTitle.Text,
                    Description = txtDescription.Text,
                    TargetAmount = targetAmount,
                    EndDate = dtpEndDate.Value,
                    Status = "Active"
                };

                DataAccess.CreateCampaign(newCampaign);
                MessageBox.Show("Campaign created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving campaign: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
