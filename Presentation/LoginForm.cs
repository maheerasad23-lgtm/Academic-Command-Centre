using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AcademicCommandCenter.BusinessLogic;

namespace AcademicCommandCenter.Presentation
{
    public class LoginForm : Form
    {
        private UserService userService = new UserService();
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegister;
        private Timer animationTimer;
        private float opacity = 0;

        public LoginForm()
        {
            this.Text = "Student Wellness & Productivity System";
            this.Size = new Size(550, 500);
            this.BackColor = Color.FromArgb(18, 12, 30);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0;

            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(18, 12, 30), Color.FromArgb(45, 25, 70), 45f))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.FromArgb(50, 156, 39, 176), 2))
                {
                    e.Graphics.DrawEllipse(pen, this.Width - 150, -50, 200, 200);
                    e.Graphics.DrawEllipse(pen, -80, this.Height - 150, 250, 250);
                }
            };

            SetupUI();

            animationTimer = new Timer();
            animationTimer.Interval = 20;
            animationTimer.Tick += (s, e) =>
            {
                if (opacity < 1)
                {
                    opacity += 0.05f;
                    this.Opacity = opacity;
                }
                else
                {
                    animationTimer.Stop();
                }
            };
            animationTimer.Start();
        }

        private void SetupUI()
        {
            Panel titlePanel = new Panel()
            {
                Height = 140,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            Label lblMainTitle = new Label()
            {
                Text = "🌸 WELLNESS HUB",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(0, 20, 0, 0)
            };

            Label lblSubtitle = new Label()
            {
                Text = "Track • Achieve • Thrive",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 170, 255),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            titlePanel.Controls.Add(lblSubtitle);
            titlePanel.Controls.Add(lblMainTitle);

            Panel loginPanel = new Panel()
            {
                Size = new Size(380, 280),
                Location = new Point(85, 160),
                BackColor = Color.FromArgb(30, 25, 45, 200)
            };
            loginPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRectangle(loginPanel.ClientRectangle, 20))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(35, 30, 55, 230)))
                using (Pen border = new Pen(Color.FromArgb(80, 156, 39, 176), 1))
                {
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(border, path);
                }
            };

            Panel usernameContainer = CreateIconTextBox("👤", "Username");
            usernameContainer.Location = new Point(40, 40);
            txtUsername = usernameContainer.Tag as TextBox;

            Panel passwordContainer = CreateIconTextBox("🔒", "Password");
            passwordContainer.Location = new Point(40, 110);
            txtPassword = passwordContainer.Tag as TextBox;
            txtPassword.PasswordChar = '•';

            CheckBox chkRemember = new CheckBox()
            {
                Text = "Remember me",
                Location = new Point(45, 175),
                ForeColor = Color.FromArgb(200, 180, 255),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9)
            };

            btnLogin = new Button()
            {
                Text = "✨ LOGIN ✨",
                Location = new Point(40, 210),
                Width = 140,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(156, 39, 176)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Paint += (s, e) =>
            {
                Rectangle rect = btnLogin.ClientRectangle;
                using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                    Color.FromArgb(156, 39, 176), Color.FromArgb(103, 58, 183), 90f))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
                TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font, rect, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnLogin.Click += BtnLogin_Click;

            LinkLabel lnkRegister = new LinkLabel()
            {
                Text = "Don't have an account? Sign up",
                Location = new Point(190, 220),
                LinkColor = Color.FromArgb(200, 170, 255),
                Font = new Font("Segoe UI", 9)
            };
            lnkRegister.Click += (s, e) =>
            {
                RegisterForm reg = new RegisterForm();
                reg.ShowDialog();
            };

            loginPanel.Controls.Add(usernameContainer);
            loginPanel.Controls.Add(passwordContainer);
            loginPanel.Controls.Add(chkRemember);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(lnkRegister);

            Button btnClose = new Button()
            {
                Text = "✕",
                Location = new Point(this.Width - 45, 15),
                Size = new Size(30, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.Transparent
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();

            Button btnMin = new Button()
            {
                Text = "─",
                Location = new Point(this.Width - 80, 15),
                Size = new Size(30, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.Transparent
            };
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            bool dragging = false;
            Point startPoint = new Point(0, 0);
            titlePanel.MouseDown += (s, e) => { dragging = true; startPoint = new Point(e.X, e.Y); };
            titlePanel.MouseMove += (s, e) => { if (dragging) { Point p = PointToScreen(e.Location); this.Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y); } };
            titlePanel.MouseUp += (s, e) => dragging = false;

            this.Controls.Add(btnClose);
            this.Controls.Add(btnMin);
            this.Controls.Add(loginPanel);
            this.Controls.Add(titlePanel);
        }

        private Panel CreateIconTextBox(string icon, string placeholder)
        {
            Panel container = new Panel()
            {
                Width = 300,
                Height = 45,
                BackColor = Color.FromArgb(50, 45, 70),
                BorderStyle = BorderStyle.None
            };
            container.Paint += (s, e) =>
            {
                using (GraphicsPath path = GetRoundedRectangle(container.ClientRectangle, 10))
                using (Pen border = new Pen(Color.FromArgb(100, 156, 39, 176), 1))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(border, path);
                }
            };

            Label iconLabel = new Label()
            {
                Text = icon,
                Location = new Point(12, 12),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(200, 170, 255),
                AutoSize = true
            };

            TextBox textBox = new TextBox()
            {
                Location = new Point(45, 10),
                Width = 240,
                Height = 25,
                BackColor = Color.FromArgb(50, 45, 70),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11)
            };

            textBox.Text = placeholder;
            textBox.ForeColor = Color.FromArgb(150, 140, 180);

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.White;
                }
            };
            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.FromArgb(150, 140, 180);
                }
            };

            container.Controls.Add(iconLabel);
            container.Controls.Add(textBox);
            container.Tag = textBox;
            return container;
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "Username" || string.IsNullOrWhiteSpace(username) ||
                password == "Password" || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password!", "⚠️ Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = userService.AuthenticateAndGetUserId(username, password);
            if (userId > 0)
            {
                MessageBox.Show("Login Successful! Welcome back! 🌟", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainDashboardForm dashboard = new MainDashboardForm(userId, username);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!", "❌ Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}