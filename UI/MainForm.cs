using System;
using System.Drawing;
using System.Windows.Forms;

namespace CineMate.UI
{
    public partial class MainForm : Form
    {
        private AppState state;
        // Controls
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnVisitor;
        private Button btnAdmin;
        private Label lblFooter;
        public MainForm()
        {
            state = new AppState();
            InitializeControls();
        }
        private void InitializeControls()
        {
            // Form setup
            this.Text = "CineMate System";
            this.Size = new Size(480, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            // Title label
            lblTitle = new Label();
            lblTitle.Text = "CINEMATE";
            lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 200, 255);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(130, 50);
            // Subtitle label
            lblSubtitle = new Label();
            lblSubtitle.Text = "Your Personal Movie Watchlist";
            lblSubtitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(180, 180, 200);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(120, 110);
            // Visitor button
            btnVisitor = new Button();
            btnVisitor.Text = "Visitor Login / Sign Up";
            btnVisitor.Size = new Size(280, 55);
            btnVisitor.Location = new Point(100, 180);
            btnVisitor.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnVisitor.BackColor = Color.FromArgb(0, 120, 215);
            btnVisitor.ForeColor = Color.White;
            btnVisitor.FlatStyle = FlatStyle.Flat;
            btnVisitor.FlatAppearance.BorderSize = 0;
            btnVisitor.Cursor = Cursors.Hand;
            btnVisitor.Click += BtnVisitor_Click;
            // Admin button
            btnAdmin = new Button();
            btnAdmin.Text = "Admin Login";
            btnAdmin.Size = new Size(280, 55);
            btnAdmin.Location = new Point(100, 255);
            btnAdmin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnAdmin.BackColor = Color.FromArgb(180, 0, 0);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.Click += BtnAdmin_Click;
            // Footer
            lblFooter = new Label();
            lblFooter.Text = "CineMate v1.0  |  OOP Project";
            lblFooter.Font = new Font("Segoe UI", 8);
            lblFooter.ForeColor = Color.FromArgb(100, 100, 120);
            lblFooter.AutoSize = true;
            lblFooter.Location = new Point(150, 355);
            // Add all controls
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(btnVisitor);
            this.Controls.Add(btnAdmin);
            this.Controls.Add(lblFooter);
        }
        private void BtnVisitor_Click(object sender, EventArgs e)
        {
            UserMenuFrom userMenu = new UserMenuFrom(state);
            userMenu.ShowDialog();
        }
        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            AdminLoginForm adminLogin = new AdminLoginForm(state);
            adminLogin.ShowDialog();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
