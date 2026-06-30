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
    public partial class CountMoviesForm : Form
    {
        private User currentUser;
        public CountMoviesForm(User user)
        {
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Movie Count";
            this.Size = new Size(380, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "MOVIE COUNT";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 100);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(110, 30);

            var lblCount = new Label();
            lblCount.Text = $"{currentUser.CountMovies()}";
            lblCount.Font = new Font("Segoe UI", 60, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(0, 200, 255);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(155, 80);

            var lblSub = new Label();
            lblSub.Text = $"movies in {currentUser.Username}'s watchlist";
            lblSub.Font = new Font("Segoe UI", 10);
            lblSub.ForeColor = Color.FromArgb(160, 160, 190);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(90, 165);

            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(120, 200);
            btnClose.Font = new Font("Segoe UI", 10);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblCount);
            this.Controls.Add(lblSub);
            this.Controls.Add(btnClose);
        }
        private void CountMoviesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
