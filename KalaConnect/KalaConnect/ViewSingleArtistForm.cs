using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KalaConnect
{
    public class ViewSingleArtistForm : Form
    {
        private Artist _artist;
        private string _artistName;

        public ViewSingleArtistForm(int artistID, string artistName)
        {
            _artistName = artistName;
            _artist = DataAccess.GetArtistByID(artistID);
            
            InitializeCustomUI();
            ApplyTheme();
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Artist Profile - " + _artistName;

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Height = 70;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Theme.Header;
            pnlHeader.Padding = new Padding(20, 0, 0, 0);

            Label lblHeader = new Label();
            lblHeader.Text = _artistName.ToUpper();
            lblHeader.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Dock = DockStyle.Fill;
            pnlHeader.Controls.Add(lblHeader);
            this.Controls.Add(pnlHeader);

            if (_artist == null)
            {
                Label lblError = new Label { Text = "Artist details not found.", Location = new Point(40, 100), AutoSize = true, Font = new Font("Segoe UI", 12) };
                this.Controls.Add(lblError);
                return;
            }

            int leftMargin = 40;
            int currentY = 100;

            // Profile Image (Left Side)
            PictureBox pbProfile = new PictureBox();
            pbProfile.Size = new Size(250, 250);
            pbProfile.Location = new Point(leftMargin, currentY);
            pbProfile.BorderStyle = BorderStyle.FixedSingle;
            pbProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pbProfile.BackColor = Color.White;

            if (!string.IsNullOrEmpty(_artist.ProfileImagePath) && File.Exists(_artist.ProfileImagePath))
            {
                try { pbProfile.Image = Image.FromFile(_artist.ProfileImagePath); }
                catch { /* Ignore invalid images */ }
            }
            this.Controls.Add(pbProfile);

            // Details (Right Side)
            int rightX = leftMargin + 280;
            
            Label lblCatTitle = new Label { Text = "Category:", Location = new Point(rightX, currentY), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Theme.Primary, AutoSize = true };
            this.Controls.Add(lblCatTitle);
            Label lblCatVal = new Label { Text = _artist.ArtCategory, Location = new Point(rightX + 100, currentY), Font = new Font("Segoe UI", 10), AutoSize = true };
            this.Controls.Add(lblCatVal);
            
            currentY += 40;

            Label lblExpTitle = new Label { Text = "Experience:", Location = new Point(rightX, currentY), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Theme.Primary, AutoSize = true };
            this.Controls.Add(lblExpTitle);
            Label lblExpVal = new Label { Text = _artist.ExperienceYears + " Years", Location = new Point(rightX + 100, currentY), Font = new Font("Segoe UI", 10), AutoSize = true };
            this.Controls.Add(lblExpVal);

            currentY += 40;

            Label lblBioTitle = new Label { Text = "Biography:", Location = new Point(rightX, currentY), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Theme.Primary, AutoSize = true };
            this.Controls.Add(lblBioTitle);
            currentY += 25;

            TextBox txtBio = new TextBox();
            txtBio.Location = new Point(rightX, currentY);
            txtBio.Size = new Size(400, 145);
            txtBio.Multiline = true;
            txtBio.ReadOnly = true;
            txtBio.ScrollBars = ScrollBars.Vertical;
            txtBio.Text = _artist.Bio;
            txtBio.Font = new Font("Segoe UI", 10);
            this.Controls.Add(txtBio);

            // Back Button
            RoundedButton btnBack = new RoundedButton();
            btnBack.Text = "Back";
            btnBack.Size = new Size(130, 40);
            btnBack.Location = new Point(leftMargin, this.ClientSize.Height - 70);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Theme.Primary;
            btnBack.ForeColor = Color.White;
            btnBack.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnBack);
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
        }
    }
}
