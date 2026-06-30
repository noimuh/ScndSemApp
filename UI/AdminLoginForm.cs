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
    public partial class AdminLoginForm : Form
    {
        private AppState state;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblStatus;
        private Button btnLogin;
        private Button btnBack;
        public AdminLoginForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "CineMate — Admin Login";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "ADMIN LOGIN";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 30);

            lblUsername = new Label();
            lblUsername.Text = "Admin Username:";
            lblUsername.Font = new Font("Segoe UI", 10);
            lblUsername.ForeColor = Color.FromArgb(180, 180, 200);
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(60, 100);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(280, 30);
            txtUsername.Location = new Point(60, 122);
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.BackColor = Color.FromArgb(30, 30, 50);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            lblPassword = new Label();
            lblPassword.Text = "Admin Password:";
            lblPassword.Font = new Font("Segoe UI", 10);
            lblPassword.ForeColor = Color.FromArgb(180, 180, 200);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(60, 170);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(280, 30);
            txtPassword.Location = new Point(60, 192);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.BackColor = Color.FromArgb(30, 30, 50);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '*';

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.OrangeRed;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(60, 238);

            btnLogin = new Button();
            btnLogin.Text = "Login as Admin";
            btnLogin.Size = new Size(280, 48);
            btnLogin.Location = new Point(60, 262);
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(180, 0, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            btnBack = new Button();
            btnBack.Text = " <- Back";
            btnBack.Size = new Size(100, 32);
            btnBack.Location = new Point(155, 320);
            btnBack.Font = new Font("Segoe UI", 9);
            btnBack.BackColor = Color.FromArgb(60, 60, 80);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnBack);
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            string p = txtPassword.Text.Trim();
            if (state.AdminObj.Login(u, p))
            {
                AdminPanelForm panel = new AdminPanelForm(state);
                panel.ShowDialog();
                this.Close();
            }
            else
            {
                lblStatus.Text = "Wrong credentials!";
            }
        }
        private void AdminLoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
