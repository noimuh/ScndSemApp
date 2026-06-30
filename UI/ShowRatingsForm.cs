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
    public partial class ShowRatingsForm : Form
    {
        private User currentUser;
        public ShowRatingsForm(User user)
        {
            this.currentUser = user;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Movie Ratings";
            this.Size = new Size(440, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "RATINGS";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(220, 170, 0);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(165, 20);

            var listBox = new ListBox();
            listBox.Size = new Size(360, 330);
            listBox.Location = new Point(30, 60);
            listBox.Font = new Font("Segoe UI", 11);
            listBox.BackColor = Color.FromArgb(25, 25, 45);
            listBox.ForeColor = Color.White;
            listBox.BorderStyle = BorderStyle.FixedSingle;
            if (currentUser.Watchlist.Count == 0)
            {
                listBox.Items.Add("No movies in watchlist.");
            }
            else
            {
                for (int i = 0; i < currentUser.Watchlist.Count; i++)
                {
                    float r = currentUser.Ratings[i];
                    string stars = r == 0 ? "Not rated" : $"{r} stars";
                    listBox.Items.Add($"{currentUser.Watchlist[i].Title}  ->  {stars}");
                }
            }
            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(150, 405);
            btnClose.Font = new Font("Segoe UI", 10);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(lblTitle);
            this.Controls.Add(listBox);
            this.Controls.Add(btnClose);
        }
        private void ShowRatingsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
