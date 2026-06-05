using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KalaConnect
{
    public class ArtistProfileForm : Form
    {
        private TextBox txtBio;
        private TextBox txtArtCategory;
        private TextBox txtExperienceYears;
        private PictureBox pbProfileImage;
        private RoundedButton btnUploadImage;
        private RoundedButton btnSave;
        private RoundedButton btnBack;
        private RoundedButton btnFundraisers;
        private RoundedButton btnScholarships;
        private RoundedButton btnLogout;
        
        private string loadedImagePath = string.Empty;

        public ArtistProfileForm()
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
            this.Text = "Artist Profile";

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = "ARTIST PROFILE";
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            int leftMargin = 40;
            int currentY = 100;
            int rightColumnX = 450;

            // SECTION: Bio
            Label lblBio = CreateSectionLabel("Bio / About Me", leftMargin, currentY);
            this.Controls.Add(lblBio);
            currentY += lblBio.Height + 5;

            txtBio = CreateTextBox(leftMargin, currentY, 350, true);
            this.Controls.Add(txtBio);
            currentY += txtBio.Height + 20;

            // SECTION: Art Category
            Label lblArtCat = CreateSectionLabel("Art Category", leftMargin, currentY);
            this.Controls.Add(lblArtCat);
            currentY += lblArtCat.Height + 5;

            txtArtCategory = CreateTextBox(leftMargin, currentY, 350, false);
            this.Controls.Add(txtArtCategory);
            currentY += txtArtCategory.Height + 20;

            // SECTION: Experience Years
            Label lblExp = CreateSectionLabel("Experience (Years)", leftMargin, currentY);
            this.Controls.Add(lblExp);
            currentY += lblExp.Height + 5;

            txtExperienceYears = CreateTextBox(leftMargin, currentY, 350, false);
            this.Controls.Add(txtExperienceYears);

            // SECTION: Profile Image (Right Column)
            int imgY = 100;
            Label lblImage = CreateSectionLabel("Profile Image", rightColumnX, imgY);
            this.Controls.Add(lblImage);
            imgY += lblImage.Height + 5;

            pbProfileImage = new PictureBox();
            pbProfileImage.Size = new Size(200, 200);
            pbProfileImage.Location = new Point(rightColumnX, imgY);
            pbProfileImage.BorderStyle = BorderStyle.FixedSingle;
            pbProfileImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbProfileImage.BackColor = Color.White;
            this.Controls.Add(pbProfileImage);
            imgY += pbProfileImage.Height + 15;

            btnUploadImage = new RoundedButton();
            btnUploadImage.Text = "Upload Image";
            btnUploadImage.Size = new Size(200, 40);
            btnUploadImage.Location = new Point(rightColumnX, imgY);
            btnUploadImage.BackColor = Theme.Primary;
            btnUploadImage.ForeColor = Color.White;
            btnUploadImage.Click += BtnUploadImage_Click;
            this.Controls.Add(btnUploadImage);

            // BUTTONS
            btnBack = new RoundedButton();
            btnBack.Text = "Back";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            btnFundraisers = new RoundedButton();
            btnFundraisers.Text = "Fundraisers";
            btnFundraisers.Size = new Size(130, 40);
            btnFundraisers.Location = new Point(leftMargin + 150, this.ClientSize.Height - 70);
            btnFundraisers.BackColor = Theme.Primary;
            btnFundraisers.ForeColor = Color.White;
            btnFundraisers.Click += (s, e) => { new ViewCampaignForm().ShowDialog(); };
            this.Controls.Add(btnFundraisers);

            btnScholarships = new RoundedButton();
            btnScholarships.Text = "Scholarships";
            btnScholarships.Size = new Size(130, 40);
            btnScholarships.Location = new Point(leftMargin + 300, this.ClientSize.Height - 70);
            btnScholarships.BackColor = Theme.Primary;
            btnScholarships.ForeColor = Color.White;
            btnScholarships.Click += (s, e) => { new ScholarshipListForm().ShowDialog(); };
            this.Controls.Add(btnScholarships);

            btnLogout = new RoundedButton();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.Location = new Point(leftMargin + 450, this.ClientSize.Height - 70);
            btnLogout.BackColor = Theme.Danger;
            btnLogout.ForeColor = Color.White;
            btnLogout.Click += BtnLogout_Click;
            this.Controls.Add(btnLogout);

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
                txt.Height = 150;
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

        private void BtnUploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Profile Image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    loadedImagePath = ofd.FileName;
                    pbProfileImage.Image = Image.FromFile(loadedImagePath);
                }
            }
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
            if (string.IsNullOrWhiteSpace(txtBio.Text))
            {
                MessageBox.Show("Please provide a Bio.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // In a real application, you might copy the image to a standard local folder
            // For now, we'll store the direct path
            string newImagePath = loadedImagePath;
            if (!string.IsNullOrEmpty(loadedImagePath))
            {
                try
                {
                    // Copy image to a local directory for persistency (optional, simple logic)
                    string appDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ArtistImages");
                    if (!Directory.Exists(appDir)) Directory.CreateDirectory(appDir);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(loadedImagePath);
                    string destPath = Path.Combine(appDir, fileName);
                    File.Copy(loadedImagePath, destPath, true);
                    newImagePath = destPath; // Use relative/copied path
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not copy image: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    newImagePath = loadedImagePath; // fallback
                }
            }

            int.TryParse(txtExperienceYears.Text, out int exp);
            Artist newArtist = new Artist
            {
                UserID = Session.LoggedInUserID > 0 ? Session.LoggedInUserID : 1, // Fallback if not logged in
                ArtCategory = txtArtCategory.Text,
                ExperienceYears = exp,
                Bio = txtBio.Text,
                ProfileImagePath = newImagePath
            };

            bool success = DataAccess.CreateArtist(newArtist);

            if (success)
            {
                MessageBox.Show("Artist Profile saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error saving profile.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
