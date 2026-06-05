using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class CreateEventForm : Form
    {
        private TextBox txtTitle;
        private TextBox txtDescription;
        private TextBox txtLocation;
        private DateTimePicker dtpEventDate;
        private RoundedButton btnSave;
        private RoundedButton btnCancel;

        public CreateEventForm()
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
            this.Text = "Create Event";

            // Header Panel
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "CREATE EVENT";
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
            Label lblTitle = CreateSectionLabel("Event Title", leftMargin, currentY);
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
            Label lblDate = CreateSectionLabel("Event Date", rightColumnX, imgY);
            this.Controls.Add(lblDate);
            imgY += lblDate.Height + 5;

            dtpEventDate = new DateTimePicker();
            dtpEventDate.Location = new Point(rightColumnX, imgY);
            dtpEventDate.Width = 350;
            dtpEventDate.Font = new Font("Segoe UI", 10);
            dtpEventDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpEventDate);
            imgY += dtpEventDate.Height + 20;

            Label lblLocation = CreateSectionLabel("Location", rightColumnX, imgY);
            this.Controls.Add(lblLocation);
            imgY += lblLocation.Height + 5;

            txtLocation = CreateTextBox(rightColumnX, imgY, 350, true);
            this.Controls.Add(txtLocation);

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
            btnSave.Text = "Create Event";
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
                string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int organizerId = DataAccess.GetOrganizerIDByUserID(Session.LoggedInUserID);
            if (organizerId == 0)
            {
                MessageBox.Show("Could not find your Organizer Profile. Please save your Organizer Profile details first before creating an event.", "Profile Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Event newEvent = new Event
            {
                OrganizerID = organizerId,
                EventTitle = txtTitle.Text,
                EventDescription = txtDescription.Text,
                EventDate = dtpEventDate.Value,
                Location = txtLocation.Text
            };

            bool success = DataAccess.CreateEvent(newEvent);
            
            if(success)
            {
                MessageBox.Show("Event created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error saving Event.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
