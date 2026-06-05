using System;
using System.Drawing;
using System.Windows.Forms;

namespace KalaConnect
{
    public class OrganizerProfileForm : Form
    {
        private TextBox txtOrganizationName;
        private TextBox txtContactNumber;
        private TextBox txtDescription;
        private RoundedButton btnSave;
        private RoundedButton btnBack;
        private RoundedButton btnCreateEvent;
        private RoundedButton btnLogout;

        public OrganizerProfileForm()
        {
            InitializeCustomUI();
            ApplyTheme();
            LoadProfile();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Organizer Profile";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "ORGANIZER PROFILE";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            int leftMargin = 40;
            int currentY = 100;

            // SECTION: Organization Name
            Label lblOrgName = CreateSectionLabel("Organization Name", leftMargin, currentY);
            this.Controls.Add(lblOrgName);
            currentY += lblOrgName.Height + 5;

            txtOrganizationName = CreateTextBox(leftMargin, currentY, 400, false);
            this.Controls.Add(txtOrganizationName);
            currentY += txtOrganizationName.Height + 30;

            // SECTION: Contact Number
            Label lblContact = CreateSectionLabel("Contact Number", leftMargin, currentY);
            this.Controls.Add(lblContact);
            currentY += lblContact.Height + 5;

            txtContactNumber = CreateTextBox(leftMargin, currentY, 400, false);
            this.Controls.Add(txtContactNumber);
            currentY += txtContactNumber.Height + 20;

            // SECTION: Description
            Label lblDesc = CreateSectionLabel("Description", leftMargin, currentY);
            this.Controls.Add(lblDesc);
            currentY += lblDesc.Height + 5;

            txtDescription = CreateTextBox(leftMargin, currentY, 400, true);
            this.Controls.Add(txtDescription);

            // BUTTONS
            btnBack = new RoundedButton();
            btnBack.Text = "Back";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            btnLogout = new RoundedButton();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.Location = new Point(leftMargin + 150, this.ClientSize.Height - 70);
            btnLogout.BackColor = Theme.Danger;
            btnLogout.ForeColor = Color.White;
            btnLogout.Click += BtnLogout_Click;
            this.Controls.Add(btnLogout);

            btnCreateEvent = new RoundedButton();
            btnCreateEvent.Text = "Create Event";
            btnCreateEvent.Size = new Size(150, 40);
            btnCreateEvent.Location = new Point(this.ClientSize.Width - 320 - leftMargin, this.ClientSize.Height - 70);
            btnCreateEvent.BackColor = Theme.Primary;
            btnCreateEvent.ForeColor = Color.White;
            btnCreateEvent.Click += (s, e) => { new CreateEventForm().ShowDialog(); };
            this.Controls.Add(btnCreateEvent);

            btnSave = new RoundedButton();
            btnSave.Text = "Save Profile";
            btnSave.Size = new Size(150, 40);
            btnSave.Location = new Point(this.ClientSize.Width - 150 - leftMargin, this.ClientSize.Height - 70);
            btnSave.BackColor = Theme.Accent;
            btnSave.ForeColor = Color.White;
            btnSave.Click += BtnSave_Click;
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

        private void LoadProfile()
        {
            // In a full implementation, you'd fetch existing profile using Session.LoggedInUserID
            // For now, this just prepares the form for creating a new profile.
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrganizationName.Text) || string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Organizer newOrganizer = new Organizer
            {
                UserID = Session.LoggedInUserID > 0 ? Session.LoggedInUserID : 1, // Fallback
                OrganizationName = txtOrganizationName.Text,
                ContactNumber = txtContactNumber.Text,
                Description = txtDescription.Text
            };

            bool success = DataAccess.CreateOrganizer(newOrganizer);

            if (success)
            {
                MessageBox.Show("Organizer Profile saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error saving profile.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
