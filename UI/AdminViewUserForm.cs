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
    public partial class AdminViewUserForm : Form
    {
        private AppState state;
        public AdminViewUserForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Admin — View All Users";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "ALL USERS";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(140, 20);

            var lblCount = new Label();
            lblCount.Text = $"Total registered users: {state.Users.Count}";
            lblCount.Font = new Font("Segoe UI", 10);
            lblCount.ForeColor = Color.FromArgb(160, 160, 190);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(30, 62);

            var listBox = new ListBox();
            listBox.Size = new Size(340, 280);
            listBox.Location = new Point(30, 88);
            listBox.Font = new Font("Segoe UI", 11);
            listBox.BackColor = Color.FromArgb(25, 25, 45);
            listBox.ForeColor = Color.White;
            listBox.BorderStyle = BorderStyle.FixedSingle;

            if (state.Users.Count == 0)
            {
                listBox.Items.Add("(No users registered yet)");
            }
            else
            {
                foreach (var u in state.Users)
                    listBox.Items.Add($"{u.Username}  [{u.GetRole()}]  —  {u.CountMovies()} movie(s)");
            }

            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(140, 385);
            btnClose.Font = new Font("Segoe UI", 10);
            btnClose.BackColor = Color.FromArgb(60, 60, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblCount);
            this.Controls.Add(listBox);
            this.Controls.Add(btnClose);
        }
        private void AdminViewUserForm_Load(object sender, EventArgs e)
        {

        }
    }
}
