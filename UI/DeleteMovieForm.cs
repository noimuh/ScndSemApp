using CineMate.BL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class DeleteMovieForm : Form
    {
        private AppState state;
        private User currentUser;
        private Label lblTitle;
        private Label lblInstruction;
        private ListBox listWatchlist;
        private Label lblStatus;
        private Button btnDelete;
        private Button btnClose;
        public DeleteMovieForm(AppState state, User user)
        {
            this.state = state;
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Delete Movie from Watchlist";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "DELETE MOVIE";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 20);

            lblInstruction = new Label();
            lblInstruction.Text = "Your watchlist (click to select a movie to delete):";
            lblInstruction.Font = new Font("Segoe UI", 9);
            lblInstruction.ForeColor = Color.FromArgb(160, 160, 190);
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(30, 65);

            listWatchlist = new ListBox();
            listWatchlist.Size = new Size(340, 220);
            listWatchlist.Location = new Point(30, 88);
            listWatchlist.Font = new Font("Segoe UI", 11);
            listWatchlist.BackColor = Color.FromArgb(25, 25, 45);
            listWatchlist.ForeColor = Color.White;
            listWatchlist.BorderStyle = BorderStyle.FixedSingle;

            RefreshList();

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.OrangeRed;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 320);

            btnDelete = new Button();
            btnDelete.Text = "Delete Selected Movie";
            btnDelete.Size = new Size(340, 48);
            btnDelete.Location = new Point(30, 350);
            btnDelete.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnDelete.BackColor = Color.FromArgb(180, 40, 40);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += BtnDelete_Click;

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
            this.Controls.Add(lblInstruction);
            this.Controls.Add(listWatchlist);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClose);
        }
        private void RefreshList()
        {
            listWatchlist.Items.Clear();
            foreach (var m in currentUser.Watchlist)
                listWatchlist.Items.Add(m.Title);
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (listWatchlist.SelectedItem == null)
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Please select a movie to delete!";
                return;
            }
            string selected = listWatchlist.SelectedItem.ToString();
            if (currentUser.DeleteMovie(selected))
            {
                state.SaveUsers();
                lblStatus.ForeColor = Color.LimeGreen;
                lblStatus.Text = $"'{selected}' deleted from watchlist!";
                RefreshList();
            }
            else
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Movie not found!";
            }
        }
        private void DeleteMovieForm_Load(object sender, EventArgs e)
        {

        }
    }
}
