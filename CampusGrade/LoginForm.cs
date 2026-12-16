
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CampusGrade.Models;
using CampusGrade.Services;

namespace CampusGrade
{
    public class LoginForm : Form
    {
        private readonly AuthenticationService authService =
            new AuthenticationService();

        private readonly Color ivory =
            Color.FromArgb(246, 241, 232);

        private readonly Color plum =
            Color.FromArgb(73, 53, 72);

        private readonly Color terracotta =
            Color.FromArgb(217, 130, 85);

        private readonly Color mutedText =
            Color.FromArgb(125, 116, 119);

        private Panel cardPanel;
        private Panel headerPanel;

        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblFeedback;

        private Label lblFullName;
        private Label lblUsername;
        private Label lblPassword;

        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;

        private Button btnMain;
        private Button btnSwitch;

        private bool isRegistering = false;

        public StudentAccount LoggedInStudent { get; private set; }

        public LoginForm()
        {
            InitializeLoginScreen();
        }

        private void InitializeLoginScreen()
        {
            Text = "CampusGrade | Student Login";

            Size = new Size(1100, 760);
            MinimumSize = new Size(1000, 700);

            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ivory;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            CreateLoginCard();
            ShowLoginMode();
        }

        private void CreateLoginCard()
        {
            cardPanel = new Panel
            {
                Size = new Size(680, 500),
                BackColor = ivory
            };

            cardPanel.Resize += (sender, e) =>
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = 18;

                    path.AddArc(0, 0, radius, radius, 180, 90);
                    path.AddArc(
                        cardPanel.Width - radius,
                        0, radius, radius, 270, 90);

                    path.AddArc(
                        cardPanel.Width - radius,
                        cardPanel.Height - radius,
                        radius, radius, 0, 90);

                    path.AddArc(
                        0,
                        cardPanel.Height - radius,
                        radius, radius, 90, 90);

                    path.CloseFigure();

                    cardPanel.Region = new Region(path);
                }
            };

            headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(680, 85),
                BackColor = plum
            };

            Label lblLogo = new Label
            {
                Text = "campusgrade.",
                Font = new Font(
                    "Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 13),
                AutoSize = true
            };

            Label lblTagline = new Label
            {
                Text = "YOUR ACADEMIC JOURNEY STARTS HERE",
                Font = new Font(
                    "Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 218, 230),
                Location = new Point(32, 58),
                AutoSize = true
            };

            headerPanel.Controls.Add(lblLogo);
            headerPanel.Controls.Add(lblTagline);

            lblHeading = new Label
            {
                Font = new Font(
                    "Segoe UI", 19, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(30, 105),
                AutoSize = true
            };

            lblSubtitle = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = mutedText,
                Location = new Point(32, 145),
                AutoSize = true
            };

            lblFullName = CreateLabel("Full name");
            lblUsername = CreateLabel("Student username");
            lblPassword = CreateLabel("Password");

            txtFullName = CreateInput();
            txtUsername = CreateInput();
            txtPassword = CreateInput();

            txtPassword.UseSystemPasswordChar = true;

            lblFeedback = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Firebrick,
                Location = new Point(30, 365),
                Size = new Size(620, 25)
            };

            btnMain = CreateButton("Sign In");
            btnMain.Click += BtnMain_Click;

            btnSwitch = new Button
            {
                Text = "New student? Create an account",
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Regular),
                ForeColor = plum,
                BackColor = ivory,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnSwitch.FlatAppearance.BorderSize = 0;
            btnSwitch.Click += BtnSwitch_Click;

            cardPanel.Controls.Add(headerPanel);

            cardPanel.Controls.Add(lblHeading);
            cardPanel.Controls.Add(lblSubtitle);

            cardPanel.Controls.Add(lblFullName);
            cardPanel.Controls.Add(lblUsername);
            cardPanel.Controls.Add(lblPassword);

            cardPanel.Controls.Add(txtFullName);
            cardPanel.Controls.Add(txtUsername);
            cardPanel.Controls.Add(txtPassword);

            cardPanel.Controls.Add(lblFeedback);
            cardPanel.Controls.Add(btnMain);
            cardPanel.Controls.Add(btnSwitch);

            Controls.Add(cardPanel);

            CenterCard();
        }

        private void CenterCard()
        {
            cardPanel.Location = new Point(
                (ClientSize.Width - cardPanel.Width) / 2,
                (ClientSize.Height - cardPanel.Height) / 2);
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),
                ForeColor = plum,
                AutoSize = true
            };
        }

        private TextBox CreateInput()
        {
            return new TextBox
            {
                Size = new Size(620, 38),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
        }

        private Button CreateButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(620, 44),
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = terracotta,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void ShowLoginMode()
        {
            isRegistering = false;

            cardPanel.Height = 470;
            CenterCard();

            lblHeading.Text = "Welcome back.";
            lblSubtitle.Text =
                "Sign in to access your academic dashboard.";

            lblFullName.Visible = false;
            txtFullName.Visible = false;

            lblUsername.Text = "Student username";
            lblUsername.Location = new Point(30, 190);
            txtUsername.Location = new Point(30, 215);

            lblPassword.Location = new Point(30, 270);
            txtPassword.Location = new Point(30, 295);

            txtUsername.PlaceholderText = "Enter your username";
            txtPassword.PlaceholderText = "Enter your password";

            lblFeedback.Location = new Point(30, 345);

            btnMain.Text = "Sign In";
            btnMain.Location = new Point(30, 380);

            btnSwitch.Text =
                "New student? Create an account";

            btnSwitch.Location = new Point(30, 430);
            btnSwitch.Size = new Size(620, 30);

            lblFeedback.Text = "";
            lblFeedback.ForeColor = Color.Firebrick;

            txtPassword.Clear();
        }

        private void ShowRegistrationMode()
        {
            isRegistering = true;

            cardPanel.Height = 500;
            CenterCard();

            lblHeading.Text = "Create account.";
            lblSubtitle.Text =
                "Set up your personal student profile.";

            lblFullName.Visible = true;
            txtFullName.Visible = true;

            lblFullName.Location = new Point(30, 180);
            txtFullName.Location = new Point(30, 203);

            lblUsername.Text = "Choose a username";
            lblUsername.Location = new Point(30, 250);
            txtUsername.Location = new Point(30, 273);

            lblPassword.Location = new Point(30, 320);
            txtPassword.Location = new Point(30, 343);

            txtFullName.PlaceholderText = "Enter your full name";
            txtUsername.PlaceholderText = "Choose your username";
            txtPassword.PlaceholderText =
                "Create a password (8+ characters)";

            lblFeedback.Location = new Point(30, 390);

            btnMain.Text = "Create Account";
            btnMain.Location = new Point(30, 420);

            btnSwitch.Text =
                "Already have an account? Sign in";

            btnSwitch.Location = new Point(30, 465);
            btnSwitch.Size = new Size(620, 30);

            lblFeedback.Text = "";
            lblFeedback.ForeColor = Color.Firebrick;

            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void BtnSwitch_Click(
            object sender, EventArgs e)
        {
            if (isRegistering)
                ShowLoginMode();
            else
                ShowRegistrationMode();
        }

        private void BtnMain_Click(
            object sender, EventArgs e)
        {
            if (isRegistering)
                RegisterStudent();
            else
                LoginStudent();
        }

        private void RegisterStudent()
        {
            bool success = authService.Register(
                txtFullName.Text,
                txtUsername.Text,
                txtPassword.Text,
                out string message);

            lblFeedback.Text = message;

            if (success)
            {
                ShowLoginMode();

                txtUsername.Text = "";
                txtPassword.Text = "";

                lblFeedback.Text =
                    "Account created. Please sign in.";

                lblFeedback.ForeColor =
                    Color.FromArgb(65, 125, 85);
            }
            else
            {
                lblFeedback.ForeColor = Color.Firebrick;
            }
        }

        private void LoginStudent()
        {
            bool success = authService.Login(
                txtUsername.Text,
                txtPassword.Text,
                out StudentAccount account,
                out string message);

            lblFeedback.Text = message;

            if (success)
            {
                LoggedInStudent = account;

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblFeedback.ForeColor = Color.Firebrick;
            }
        }
    }
}
