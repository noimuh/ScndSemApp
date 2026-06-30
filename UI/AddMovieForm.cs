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
    public partial class AddMovieForm : Form
    {
        private AppState state;
        private User currentUser;
        private Label lblTitle;
        private Label lblAvailable;
        private ListBox listMovies;
        private Label lblStatus;
        private Button btnAdd;
        private Button btnClose;
        public AddMovieForm(AppState state, User user)
        {
            this.state = state;
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Add Movie to Watchlist";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "ADD MOVIE";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(140, 20);

            lblAvailable = new Label();
            lblAvailable.Text = "Available movies in system (click to select):";
            lblAvailable.Font = new Font("Segoe UI", 9);
            lblAvailable.ForeColor = Color.FromArgb(160, 160, 190);
            lblAvailable.AutoSize = true;
            lblAvailable.Location = new Point(30, 65);

            listMovies = new ListBox();
            listMovies.Size = new Size(340, 220);
            listMovies.Location = new Point(30, 88);
            listMovies.Font = new Font("Segoe UI", 11);
            listMovies.BackColor = Color.FromArgb(25, 25, 45);
            listMovies.ForeColor = Color.White;
            listMovies.BorderStyle = BorderStyle.FixedSingle;
            listMovies.SelectionMode = SelectionMode.One;
            foreach (var m in state.Movies)
            {
                listMovies.Items.Add(m.Title);
            }
            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 320);

            btnAdd = new Button();
            btnAdd.Text = "Add Selected Movie";
            btnAdd.Size = new Size(340, 48);
            btnAdd.Location = new Point(30, 350);
            btnAdd.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += BtnAdd_Click;

            btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(100, 32);
            btnClose.Location = new Point(155, 408);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblAvailable);
            this.Controls.Add(listMovies);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnClose);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (listMovies.SelectedItem == null)
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Please select a movie first!";
                return;
            }

            string selected = listMovies.SelectedItem.ToString();
            if (currentUser.AddMovie(selected))
            {
                state.SaveUsers();
                lblStatus.ForeColor = Color.LimeGreen;
                lblStatus.Text = $"'{selected}' added to your watchlist!";
            }
            else
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = $"'{selected}' is already in your watchlist!";
            }
        }
        private void AddMovieForm_Load(object sender, EventArgs e)
        {

        }
    }
}
