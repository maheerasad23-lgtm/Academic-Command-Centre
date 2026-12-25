using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AcademicCommandCenter.BusinessLogic;

namespace AcademicCommandCenter.Presentation
{
    public class RegisterForm : Form
    {
        private UserService userService = new UserService();
        private TextBox txtUsername, txtPassword, txtConfirmPassword;
        private Button btnRegister, btnCancel;

        public RegisterForm()
        {
            this.Text = "Create Account";
            this.Size = new Size(450, 480);
            this.BackColor = Color.FromArgb(18, 12, 30);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            SetupUI();
        }

        private void SetupUI()
        {
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(18, 12, 30), Color.FromArgb(45, 25, 70), 45f))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            // Title
            Label lblTitle = new Label()
            {
                Text = "🌸 CREATE ACCOUNT",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(110, 30),
                AutoSize = true
            };

            // Input fields
            Label lblUsername = new Label()
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 170, 255),
                Location = new Point(50, 90)
            };
            txtUsername = new TextBox()
            {
                Location = new Point(50, 115),
                Width = 340,
                Height = 35,
                BackColor = Color.FromArgb(50, 45, 70),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11)
            };
            AddUnderline(txtUsername);

            Label lblPassword = new Label()
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 170, 255),
                Location = new Point(50, 170)
            };
            txtPassword = new TextBox()
            {
                Location = new Point(50, 195),
                Width = 340,
                Height = 35,
                BackColor = Color.FromArgb(50, 45, 70),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                PasswordChar = '•',
                Font = new Font("Segoe UI", 11)
            };
            AddUnderline(txtPassword);

            Label lblConfirm = new Label()
            {
                Text = "CONFIRM PASSWORD",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 170, 255),
                Location = new Point(50, 250)
            };
            txtConfirmPassword = new TextBox()
            {
                Location = new Point(50, 275),
                Width = 340,
                Height = 35,
                BackColor = Color.FromArgb(50, 45, 70),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                PasswordChar = '•',
                Font = new Font("Segoe UI", 11)
            };
            AddUnderline(txtConfirmPassword);

            // Buttons
            btnRegister = new Button()
            {
                Text = "✨ REGISTER ✨",
                Location = new Point(60, 340),
                Width = 150,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button()
            {
                Text = "CANCEL",
                Location = new Point(230, 340),
                Width = 150,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(80, 70, 100),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            // Close button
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
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(btnClose);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblConfirm);
            this.Controls.Add(txtConfirmPassword);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnCancel);
        }

        private void AddUnderline(TextBox textBox)
        {
            Panel underline = new Panel()
            {
                Location = new Point(textBox.Location.X, textBox.Location.Y + textBox.Height),
                Size = new Size(textBox.Width, 2),
                BackColor = Color.FromArgb(156, 39, 176)
            };
            this.Controls.Add(underline);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username is required!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userService.RegisterUser(username, password))
            {
                MessageBox.Show("Registration Successful! Please login. 🌟", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Username already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}