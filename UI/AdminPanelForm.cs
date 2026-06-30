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
    public partial class AdminPanelForm : Form
    {
        private AppState state;
        private Label lblTitle;
        private Label lblWelcome;
        private Button btnViewUsers;
        private Button btnViewMovies;
        private Button btnAddMovie;
        private Button btnDeleteMovie;
        private Button btnLogout;
        public AdminPanelForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "CineMate — Admin Panel";
            this.Size = new Size(460, 490);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "ADMIN PANEL";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(150, 20);

            lblWelcome = new Label();
            lblWelcome.Text = $"{state.AdminObj.GetWelcomeMessage()}  |  Role: {state.AdminObj.GetRole()}";
            lblWelcome.Font = new Font("Segoe UI", 9);
            lblWelcome.ForeColor = Color.FromArgb(150, 150, 180);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(40, 60);

            Button MakeButton(string text, Color color, int y)
            {
                var btn = new Button();
                btn.Text = text;
                btn.Size = new Size(360, 52);
                btn.Location = new Point(48, y);
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.BackColor = color;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                return btn;
            }

            btnViewUsers = MakeButton("View All Users", Color.FromArgb(0, 100, 180), 95);
            btnViewMovies = MakeButton("View All Movies", Color.FromArgb(60, 100, 160), 160);
            btnAddMovie = MakeButton("Add Movie to System", Color.FromArgb(0, 140, 70), 225);
            btnDeleteMovie = MakeButton("Delete Movie from System", Color.FromArgb(160, 30, 30), 290);

            btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(130, 36);
            btnLogout.Location = new Point(160, 380);
            btnLogout.Font = new Font("Segoe UI", 10);
            btnLogout.BackColor = Color.FromArgb(60, 60, 80);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += (s, e) => this.Close();

            btnViewUsers.Click += (s, e) => new AdminViewUserForm(state).ShowDialog();
            btnViewMovies.Click += (s, e) => new AdminViewMoviesForm(state).ShowDialog();
            btnAddMovie.Click += (s, e) => new AdminAddMovieForm(state).ShowDialog();
            btnDeleteMovie.Click += (s, e) => new AdminDeleteMovieForm(state).ShowDialog();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblWelcome);
            this.Controls.Add(btnViewUsers);
            this.Controls.Add(btnViewMovies);
            this.Controls.Add(btnAddMovie);
            this.Controls.Add(btnDeleteMovie);
            this.Controls.Add(btnLogout);
        }
        private void AdminPanelForm_Load(object sender, EventArgs e)
        {

        }
    }
}
