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
    public partial class AdminDeleteMovieForm : Form
    {
        private AppState state;
        private ListBox listMovies;
        private Label lblStatus;
        public AdminDeleteMovieForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Admin — Delete Movie";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "DELETE MOVIE";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 20);

            var lblHint = new Label();
            lblHint.Text = "Select a movie to remove from the system:";
            lblHint.Font = new Font("Segoe UI", 9);
            lblHint.ForeColor = Color.FromArgb(160, 160, 190);
            lblHint.AutoSize = true;
            lblHint.Location = new Point(30, 65);

            listMovies = new ListBox();
            listMovies.Size = new Size(340, 220);
            listMovies.Location = new Point(30, 88);
            listMovies.Font = new Font("Segoe UI", 11);
            listMovies.BackColor = Color.FromArgb(25, 25, 45);
            listMovies.ForeColor = Color.White;
            listMovies.BorderStyle = BorderStyle.FixedSingle;

            RefreshList();

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 320);

            var btnDelete = new Button();
            btnDelete.Text = "Delete Selected Movie";
            btnDelete.Size = new Size(340, 50);
            btnDelete.Location = new Point(30, 350);
            btnDelete.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnDelete.BackColor = Color.FromArgb(160, 30, 30);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += BtnDelete_Click;

            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(100, 32);
            btnClose.Location = new Point(155, 410);
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblHint);
            this.Controls.Add(listMovies);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClose);
        }
        private void RefreshList()
        {
            listMovies.Items.Clear();
            foreach (var m in state.Movies)
                listMovies.Items.Add(m.Title);
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (listMovies.SelectedItem == null)
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Please select a movie first!";
                return;
            }

            string selected = listMovies.SelectedItem.ToString();
            int removed = 0;
            for (int i = 0; i < state.Movies.Count; i++)
            {
                if (state.Movies[i].Title.Equals(selected, StringComparison.OrdinalIgnoreCase))
                {
                    state.Movies.RemoveAt(i);
                    removed++;
                    i--;
                }
            }
            if (removed > 0)
            {
                state.SaveMovies();
                lblStatus.ForeColor = Color.LimeGreen;
                lblStatus.Text = $"'{selected}' deleted from system!";
                RefreshList();
            }
            else
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Movie not found!";
            }
        }
        private void AdminDeleteMovieForm_Load(object sender, EventArgs e)
        {

        }
    }
}
