using CineMate.BL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class SearchMovieForm : Form
    {
        private User currentUser;
        private TextBox txtSearch;
        private Label lblResult;
        private Button btnSearch;
        private Button btnClose;
        public SearchMovieForm(User user)
        {
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Search Movie";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "SEARCH WATCHLIST";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(180, 100, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(110, 25);

            var lblHint = new Label();
            lblHint.Text = "Enter movie name to search:";
            lblHint.Font = new Font("Segoe UI", 10);
            lblHint.ForeColor = Color.FromArgb(160, 160, 190);
            lblHint.AutoSize = true;
            lblHint.Location = new Point(30, 80);

            txtSearch = new TextBox();
            txtSearch.Size = new Size(340, 30);
            txtSearch.Location = new Point(30, 103);
            txtSearch.Font = new Font("Segoe UI", 11);
            txtSearch.BackColor = Color.FromArgb(30, 30, 50);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            lblResult = new Label();
            lblResult.Text = "";
            lblResult.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblResult.ForeColor = Color.LimeGreen;
            lblResult.AutoSize = true;
            lblResult.Location = new Point(30, 155);

            btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(340, 48);
            btnSearch.Location = new Point(30, 190);
            btnSearch.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSearch.BackColor = Color.FromArgb(100, 60, 180);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += BtnSearch_Click;

            btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(100, 32);
            btnClose.Location = new Point(155, 250);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblHint);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblResult);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnClose);
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                lblResult.ForeColor = Color.OrangeRed;
                lblResult.Text = "Please enter a movie name!";
                return;
            }
            bool found = currentUser.SearchMovie(name);
            if (found)
            {
                lblResult.ForeColor = Color.LimeGreen;
                lblResult.Text = $"'{name}' found in your watchlist!";
            }
            else
            {
                lblResult.ForeColor = Color.OrangeRed;
                lblResult.Text = $"'{name}' not found in your watchlist.";
            }
        }
        private void SearchMovieForm_Load(object sender, EventArgs e)
        {

        }
    }
}
