using CineMate.BL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class SignUpForm : Form
    {
        private AppState state;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblStatus;
        private Button btnCreate;
        private Button btnBack;
        public SignUpForm(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "CineMate — Sign Up";
            this.Size = new Size(420, 410);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "CREATE ACCOUNT";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(110, 30);

            lblUsername = new Label();
            lblUsername.Text = "Username (min 4 characters):";
            lblUsername.Font = new Font("Segoe UI", 10);
            lblUsername.ForeColor = Color.FromArgb(180, 180, 200);
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(60, 100);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(280, 30);
            txtUsername.Location = new Point(60, 125);
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.BackColor = Color.FromArgb(30, 30, 50);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            lblPassword = new Label();
            lblPassword.Text = "Password (min 6 characters):";
            lblPassword.Font = new Font("Segoe UI", 10);
            lblPassword.ForeColor = Color.FromArgb(180, 180, 200);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(60, 175);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(280, 30);
            txtPassword.Location = new Point(60, 200);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.BackColor = Color.FromArgb(30, 30, 50);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '*';

            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = Color.Red;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(60, 250);

            btnCreate = new Button();
            btnCreate.Text = "Create Account";
            btnCreate.Size = new Size(280, 48);
            btnCreate.Location = new Point(60, 285);
            btnCreate.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCreate.BackColor = Color.FromArgb(0, 160, 80);
            btnCreate.ForeColor = Color.White;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.Click += BtnCreate_Click;

            btnBack = new Button();
            btnBack.Text = " <- Back";
            btnBack.Size = new Size(90, 30);
            btnBack.Location = new Point(155, 340);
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
            this.Controls.Add(btnCreate);
            this.Controls.Add(btnBack);
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            string p = txtPassword.Text.Trim();
            if (string.IsNullOrWhiteSpace(u) || u.Length < 4)
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Username must be at least 4 characters!";
                return;
            }
            foreach (var user in state.Users)
            {
                if (user.Username.Equals(u, StringComparison.OrdinalIgnoreCase))
                {
                    lblStatus.ForeColor = Color.OrangeRed;
                    lblStatus.Text = "Username already exists!";
                    return;
                }
            }
            if (string.IsNullOrWhiteSpace(p) || p.Length < 6)
            {
                lblStatus.ForeColor = Color.OrangeRed;
                lblStatus.Text = "Password must be at least 6 characters!";
                return;
            }
            state.Users.Add(new User(u, p));
            state.SaveUsers();

            lblStatus.ForeColor = Color.LimeGreen;
            lblStatus.Text = "Account created successfully!";
            txtUsername.Clear();
            txtPassword.Clear();
        }
        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }
    }
}
