using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class AddScholarshipForm : Form
    {
        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtEligibility;
        private TextBox txtOfficialWebsite;
        private DateTimePicker dtpLastDate;
        private RoundedButton btnSave;
        private RoundedButton btnCancel;

        public AddScholarshipForm()
        {
            InitializeCustomUI();
            ApplyTheme();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Add Scholarship";

            // Header Panel
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "ADD SCHOLARSHIP (ADMIN)";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);

            this.Controls.Add(pnlHeader);

            int currentY = 100;
            int leftMargin = 40;
            int rightColumnX = 450;

            // LEFT COLUMN
            Label lblTitle = CreateSectionLabel("Scholarship Title", leftMargin, currentY);
            this.Controls.Add(lblTitle);
            currentY += lblTitle.Height + 5;

            txtTitle = CreateTextBox(leftMargin, currentY, 350, false);
            this.Controls.Add(txtTitle);
            currentY += txtTitle.Height + 20;

            Label lblDesc = CreateSectionLabel("Description", leftMargin, currentY);
            this.Controls.Add(lblDesc);
            currentY += lblDesc.Height + 5;

            txtDescription = CreateTextBox(leftMargin, currentY, 350, true);
            this.Controls.Add(txtDescription);

            // RIGHT COLUMN
            int imgY = 100;
            Label lblEligibility = CreateSectionLabel("Eligibility", rightColumnX, imgY);
            this.Controls.Add(lblEligibility);
            imgY += lblEligibility.Height + 5;

            txtEligibility = CreateTextBox(rightColumnX, imgY, 350, true);
            this.Controls.Add(txtEligibility);
            imgY += txtEligibility.Height + 20;

            Label lblLastDate = CreateSectionLabel("Last Date", rightColumnX, imgY);
            this.Controls.Add(lblLastDate);
            imgY += lblLastDate.Height + 5;

            dtpLastDate = new DateTimePicker();
            dtpLastDate.Location = new Point(rightColumnX, imgY);
            dtpLastDate.Width = 350;
            dtpLastDate.Font = new Font("Segoe UI", 10);
            dtpLastDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpLastDate);
            imgY += dtpLastDate.Height + 20;

            Label lblLink = CreateSectionLabel("Official Website", rightColumnX, imgY);
            this.Controls.Add(lblLink);
            imgY += lblLink.Height + 5;

            txtOfficialWebsite = CreateTextBox(rightColumnX, imgY, 350, false);
            this.Controls.Add(txtOfficialWebsite);

            // BUTTONS
            btnCancel = new RoundedButton();
            btnCancel.Text = "Cancel";
            btnCancel.Width = 130;
            btnCancel.Height = 40;
            btnCancel.BackColor = Theme.Primary;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnCancel.Click += BtnCancel_Click;

            btnSave = new RoundedButton();
            btnSave.Text = "Save Scholarship";
            btnSave.Width = 150;
            btnSave.Height = 40;
            btnSave.BackColor = Theme.Accent;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(this.ClientSize.Width - 150 - leftMargin, this.ClientSize.Height - 70);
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
                string.IsNullOrWhiteSpace(txtEligibility.Text))
            {
                MessageBox.Show("Please fill Title, Description, and Eligibility fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Scholarship newScholarship = new Scholarship
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Eligibility = txtEligibility.Text,
                LastDate = dtpLastDate.Value,
                OfficialWebsite = txtOfficialWebsite.Text
            };

            bool success = DataAccess.CreateScholarship(newScholarship);
            
            if(success)
            {
                MessageBox.Show("Scholarship added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error saving Scholarship.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
