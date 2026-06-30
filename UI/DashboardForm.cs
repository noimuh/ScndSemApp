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
    public partial class DashboardForm : Form
    {
        private AppState state;
        private User currentUser;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnView;
        private Button btnSearch;
        private Button btnCount;
        private Button btnRate;
        private Button btnShowRatings;
        private Button btnLogout;
        public DashboardForm(AppState state, User user)
        {
            this.state = state;
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = $"CineMate — Dashboard ({currentUser.Username})";
            this.Size = new Size(480, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblWelcome = new Label();
            lblWelcome.Text = currentUser.GetWelcomeMessage();
            lblWelcome.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(0, 200, 255);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(40, 25);

            lblRole = new Label();
            lblRole.Text = $"Role: {currentUser.GetRole()}  |  Movies: {currentUser.CountMovies()}";
            lblRole.Font = new Font("Segoe UI", 10);
            lblRole.ForeColor = Color.FromArgb(150, 150, 180);
            lblRole.AutoSize = true;
            lblRole.Location = new Point(40, 60);

            Button MakeButton(string text, Color color, int y)
            {
                var btn = new Button();
                btn.Text = text;
                btn.Size = new Size(370, 50);
                btn.Location = new Point(52, y);
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.BackColor = color;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                return btn;
            }

            btnAdd = MakeButton("Add Movie to Watchlist", Color.FromArgb(0, 120, 215), 100);
            btnDelete = MakeButton("Delete Movie from Watchlist", Color.FromArgb(180, 40, 40), 162);
            btnView = MakeButton("View My Watchlist", Color.FromArgb(60, 100, 160), 224);
            btnSearch = MakeButton("Search in Watchlist", Color.FromArgb(100, 60, 180), 286);
            btnCount = MakeButton("Count My Movies", Color.FromArgb(0, 130, 100), 348);
            btnRate = MakeButton("Rate My Movies", Color.FromArgb(180, 120, 0), 410);
            btnShowRatings = MakeButton("Show All Ratings", Color.FromArgb(60, 60, 160), 460);

            btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(120, 35);
            btnLogout.Location = new Point(175, 510);
            btnLogout.Font = new Font("Segoe UI", 10);
            btnLogout.BackColor = Color.FromArgb(60, 60, 80);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += (s, e) => this.Close();

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnView.Click += BtnView_Click;
            btnSearch.Click += BtnSearch_Click;
            btnCount.Click += BtnCount_Click;
            btnRate.Click += BtnRate_Click;
            btnShowRatings.Click += BtnShowRatings_Click;

            this.Controls.Add(lblWelcome);
            this.Controls.Add(lblRole);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnView);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnCount);
            this.Controls.Add(btnRate);
            this.Controls.Add(btnShowRatings);
            this.Controls.Add(btnLogout);
        }

        private void RefreshRoleLabel()
        {
            lblRole.Text = $"Role: {currentUser.GetRole()}  |  Movies: {currentUser.CountMovies()}";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddMovieForm f = new AddMovieForm(state, currentUser);
            f.ShowDialog();
            RefreshRoleLabel();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DeleteMovieForm f = new DeleteMovieForm(state, currentUser);
            f.ShowDialog();
            RefreshRoleLabel();
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            ViewWatchlistForm f = new ViewWatchlistForm(currentUser);
            f.ShowDialog();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchMovieForm f = new SearchMovieForm(currentUser);
            f.ShowDialog();
        }

        private void BtnCount_Click(object sender, EventArgs e)
        {
            CountMoviesForm f = new CountMoviesForm(currentUser);
            f.ShowDialog();
        }

        private void BtnRate_Click(object sender, EventArgs e)
        {
            RateMoviesForm f = new RateMoviesForm(state, currentUser);
            f.ShowDialog();
        }

        private void BtnShowRatings_Click(object sender, EventArgs e)
        {
            ShowRatingsForm f = new ShowRatingsForm(currentUser);
            f.ShowDialog();
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
