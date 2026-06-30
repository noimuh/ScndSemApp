using CineMate.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class RateMoviesForm : Form
    {
        private AppState state;
        private User currentUser;
        private int currentIndex = 0;
        private Label lblTitle;
        private Label lblMovieName;
        private Label lblInstruction;
        private TextBox txtRating;
        private Label lblStatus;
        private Button btnSubmit;
        private Button btnClose;
        public RateMoviesForm(AppState state, User user)
        {
            this.state = state;
            this.currentUser = user;
            InitializeControls();
            LoadCurrentMovie();
        }
        private void InitializeControls()
        {
            this.Text = "Rate Movies";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "RATE MOVIES";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(220, 170, 0);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 20);

            lblMovieName = new Label();
            lblMovieName.Text = "";
            lblMovieName.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblMovieName.ForeColor = Color.White;
            lblMovieName.AutoSize = true;
            lblMovieName.Location = new Point(30, 80);

            lblInstruction = new Label();
            lblInstruction.Text = "Enter rating (1 to 5):";
            lblInstruction.Font = new Font("Segoe UI", 10);
            lblInstruction.ForeColor = Color.FromArgb(160, 160, 190);
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(30, 130);

            txtRating = new TextBox();
            txtRating.Size = new Size(340, 35);
            txtRating.Location = new Point(30, 158);
            txtRating.Font = new Font("Segoe UI", 13);
            txtRating.BackColor = Color.FromArgb(30, 30, 50);
            txtRating.ForeColor = Color.White;
            txtRating.BorderStyle = BorderStyle.FixedSingle;

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.OrangeRed;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 210);

            btnSubmit = new Button();
            btnSubmit.Text = "Submit Rating";
            btnSubmit.Size = new Size(340, 50);
            btnSubmit.Location = new Point(30, 245);
            btnSubmit.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSubmit.BackColor = Color.FromArgb(180, 120, 0);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Click += BtnSubmit_Click;

            btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(100, 32);
            btnClose.Location = new Point(155, 305);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblMovieName);
            this.Controls.Add(lblInstruction);
            this.Controls.Add(txtRating);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnClose);
        }
        private void LoadCurrentMovie()
        {
            if (currentUser.Watchlist.Count == 0)
            {
                lblMovieName.Text = "No movies in watchlist!";
                btnSubmit.Enabled = false;
                return;
            }
            if (currentIndex >= currentUser.Watchlist.Count)
            {
                lblMovieName.Text = "All movies rated!";
                lblStatus.ForeColor = Color.LimeGreen;
                lblStatus.Text = "All ratings saved.";
                btnSubmit.Enabled = false;
                state.SaveUsers();
                return;
            }
            string title = currentUser.Watchlist[currentIndex].Title;
            float existing = currentUser.Ratings[currentIndex];
            lblMovieName.Text = $"Movie {currentIndex + 1}/{currentUser.Watchlist.Count}: {title}";
            lblInstruction.Text = $"Current rating: {existing} stars. Enter new (1-5):";
            txtRating.Clear();
        }
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string input = txtRating.Text.Trim();
            if (!float.TryParse(input, out float r))
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Invalid input! Enter a number between 1 and 5.";
                return;
            }
            if (!currentUser.RateMovies(currentIndex, r))
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Rating must be between 1 and 5!";
                return;
            }
            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.Text = "Rating saved!";
            currentIndex++;
            LoadCurrentMovie();
        }
        private void RateMoviesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
