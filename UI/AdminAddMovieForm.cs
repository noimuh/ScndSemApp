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
    public partial class AdminAddMovieForm : Form
    {
        private AppState state;
        private TextBox txtMovie;
        private Label lblStatus;
        public AdminAddMovieForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Admin — Add Movie";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "ADD MOVIE TO SYSTEM";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 100);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(80, 25);

            var lblHint = new Label();
            lblHint.Text = "Enter new movie title:";
            lblHint.Font = new Font("Segoe UI", 10);
            lblHint.ForeColor = Color.FromArgb(160, 160, 190);
            lblHint.AutoSize = true;
            lblHint.Location = new Point(30, 85);

            txtMovie = new TextBox();
            txtMovie.Size = new Size(340, 35);
            txtMovie.Location = new Point(30, 108);
            txtMovie.Font = new Font("Segoe UI", 12);
            txtMovie.BackColor = Color.FromArgb(30, 30, 50);
            txtMovie.ForeColor = Color.White;
            txtMovie.BorderStyle = BorderStyle.FixedSingle;

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 158);

            var btnAdd = new Button();
            btnAdd.Text = "Add Movie";
            btnAdd.Size = new Size(340, 50);
            btnAdd.Location = new Point(30, 185);
            btnAdd.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnAdd.BackColor = Color.FromArgb(0, 140, 70);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += BtnAdd_Click;

            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(100, 32);
            btnClose.Location = new Point(155, 247);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblHint);
            this.Controls.Add(txtMovie);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnClose);
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string m = txtMovie.Text.Trim();
            if (string.IsNullOrWhiteSpace(m))
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Please enter a movie title!";
                return;
            }
            foreach (var movie in state.Movies)
            {
                if (movie.Title.Equals(m, StringComparison.OrdinalIgnoreCase))
                {
                    lblStatus.ForeColor = Color.OrangeRed;
                    lblStatus.Text = "Movie already exists in system!";
                    return;
                }
            }
            state.Movies.Add(new Movie(m));
            state.SaveMovies();
            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.Text = $"'{m}' added to system!";
            txtMovie.Clear();
        }
        private void AdminAddMovieForm_Load(object sender, EventArgs e)
        {

        }
    }
}
