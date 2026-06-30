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
    public partial class AdminViewMoviesForm : Form
    {
        private AppState state;
        public AdminViewMoviesForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "Admin — View All Movies";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTitle = new Label();
            lblTitle.Text = "ALL MOVIES";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 20);

            var lblCount = new Label();
            lblCount.Text = $"Total movies in system: {state.Movies.Count}";
            lblCount.Font = new Font("Segoe UI", 10);
            lblCount.ForeColor = Color.FromArgb(160, 160, 190);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(30, 62);

            var listBox = new ListBox();
            listBox.Size = new Size(340, 300);
            listBox.Location = new Point(30, 88);
            listBox.Font = new Font("Segoe UI", 11);
            listBox.BackColor = Color.FromArgb(25, 25, 45);
            listBox.ForeColor = Color.White;
            listBox.BorderStyle = BorderStyle.FixedSingle;

            foreach (var m in state.Movies)
                listBox.Items.Add(m.GetDescription());

            var btnClose = new Button();
            btnClose.Text = " <- Back";
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(140, 405);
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
        private void AdminViewMoviesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
