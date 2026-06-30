using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class UserMenuFrom : Form
    {
        private AppState state;
        private Label lblTitle;
        private Button btnSignIn;
        private Button btnSignUp;
        private Button btnBack;
        public UserMenuFrom(AppState state)
        {
            this.state = state;
            InitializeControls();
        }
        private void InitializeControls()
        {
            this.Text = "CineMate — Visitor Menu";
            this.Size = new Size(420, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "VISITOR MENU";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 40);

            btnSignIn = new Button();
            btnSignIn.Text = "Sign In";
            btnSignIn.Size = new Size(260, 55);
            btnSignIn.Location = new Point(80, 120);
            btnSignIn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnSignIn.BackColor = Color.FromArgb(0, 120, 215);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.Click += BtnSignIn_Click;

            btnSignUp = new Button();
            btnSignUp.Text = "Sign Up";
            btnSignUp.Size = new Size(260, 55);
            btnSignUp.Location = new Point(80, 195);
            btnSignUp.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            btnSignUp.BackColor = Color.FromArgb(0, 160, 80);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.FlatAppearance.BorderSize = 0;
            btnSignUp.Cursor = Cursors.Hand;
            btnSignUp.Click += BtnSignUp_Click;

            btnBack = new Button();
            btnBack.Text = " <- Back";
            btnBack.Size = new Size(100, 35);
            btnBack.Location = new Point(155, 270);
            btnBack.Font = new Font("Segoe UI", 10);
            btnBack.BackColor = Color.FromArgb(60, 60, 80);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnSignIn);
            this.Controls.Add(btnSignUp);
            this.Controls.Add(btnBack);
        }

        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            SignInForm signIn = new SignInForm(state);
            signIn.ShowDialog();
            if (signIn.LoggedInUser != null)
                this.Close();
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUp = new SignUpForm(state);
            signUp.ShowDialog();
        }
        private void UserMenuFrom_Load(object sender, EventArgs e)
        {

        }
    }
}
