using CineMate.BL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class SignInForm : Form
    {
        private AppState state;
        public User LoggedInUser { get; private set; }
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblStatus;
        private Button btnLogin;
        private Button btnBack;
        public SignInForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "CineMate — Sign In";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "SIGN IN";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(160, 35);

            lblUsername = new Label();
            lblUsername.Text = "Username:";
            lblUsername.Font = new Font("Segoe UI", 10);
            lblUsername.ForeColor = Color.FromArgb(180, 180, 200);
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(70, 105);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(280, 30);
            txtUsername.Location = new Point(70, 128);
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.BackColor = Color.FromArgb(30, 30, 50);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            lblPassword = new Label();
            lblPassword.Text = "Password:";
            lblPassword.Font = new Font("Segoe UI", 10);
            lblPassword.ForeColor = Color.FromArgb(180, 180, 200);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(70, 175);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(280, 30);
            txtPassword.Location = new Point(70, 198);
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
            lblStatus.Location = new Point(70, 243);

            btnLogin = new Button();
            btnLogin.Text = "Sign In";
            btnLogin.Size = new Size(280, 48);
            btnLogin.Location = new Point(70, 270);
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(0, 120, 215);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            btnBack = new Button();
            btnBack.Text = " <- Back";
            btnBack.Size = new Size(90, 30);
            btnBack.Location = new Point(160, 328);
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
            foreach (var user in state.Users)
            {
                if (user.Username == u && user.Password == p)
                {
                    LoggedInUser = user;
                    DashboardForm dashboard = new DashboardForm(state, user);
                    dashboard.ShowDialog();
                    this.Close();
                    return;
                }
            }
            lblStatus.Text = "Invalid username or password!";
        }
        private void SignInForm_Load(object sender, EventArgs e)
        {

        }
    }
}
