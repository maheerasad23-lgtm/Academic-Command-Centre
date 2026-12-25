using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using AcademicCommandCenter.BusinessLogic;

namespace AcademicCommandCenter.Presentation
{
    public class MainDashboardForm : Form
    {
        private int userId;
        private string username;

        private UserService userService = new UserService();
        private TaskService taskService = new TaskService();

        private Panel sidebar, mainContent;
        private Label lblPoints;
        private Timer clockTimer;

        public MainDashboardForm(int userId, string username)
        {
            this.userId = userId;
            this.username = username;

            this.Text = "Wellness Hub";
            this.Size = new Size(1300, 750);
            this.BackColor = Color.FromArgb(18, 12, 30);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            SetupUI();
            LoadDashboard();
            StartClock();
            FadeIn();
        }

        // 🌸 FADE ANIMATION
        private void FadeIn()
        {
            this.Opacity = 0;
            Timer t = new Timer { Interval = 20 };

            t.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05;
                else t.Stop();
            };

            t.Start();
        }

        private void StartClock()
        {
            clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) =>
            {
                var lbl = mainContent.Controls.Find("lblDateTime", true);
                if (lbl.Length > 0)
                    lbl[0].Text = DateTime.Now.ToString("dddd, MMM dd • hh:mm tt");
            };
            clockTimer.Start();
        }

        private void SetupUI()
        {
            // SIDEBAR
            sidebar = new Panel
            {
                Width = 260,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(25, 18, 40)
            };

            Label logo = new Label
            {
                Text = "WELLNESS HUB",
                Dock = DockStyle.Top,
                Height = 100,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };

            lblPoints = new Label
            {
                Text = $"Points: {userService.GetUserPoints(userId)}",
                ForeColor = Color.Gold,
                Location = new Point(20, 110),
                AutoSize = true
            };

            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(lblPoints);

            string[] menu = { "Dashboard", "Tasks", "Mood", "Notes", "Nutrition", "Logout" };

            foreach (var item in menu)
            {
                Button btn = new Button
                {
                    Text = item,
                    Height = 50,
                    Dock = DockStyle.Top,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent
                };

                btn.FlatAppearance.BorderSize = 0;

                // hover effect
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = Color.FromArgb(120, 70, 180);
                    btn.ForeColor = Color.Gold;
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.White;
                };

                btn.Click += (s, e) => HandleMenu(item);
                sidebar.Controls.Add(btn);
            }

            // MAIN PANEL
            mainContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(18, 12, 30)
            };

            this.Controls.Add(mainContent);
            this.Controls.Add(sidebar);
        }

        private void LoadDashboard()
        {
            mainContent.Controls.Clear();

            int completed = taskService.GetCompletedTaskCount(userId);
            int pending = taskService.GetPendingTaskCount(userId);
            double rate = taskService.GetCompletionRate(userId);

            AddCard("Completed", completed.ToString(), Color.Green, 0);
            AddCard("Pending", pending.ToString(), Color.Orange, 220);
            AddCard("Completion", $"{rate:F1}%", Color.MediumPurple, 440);

            // Progress bar
            ProgressBar progress = new ProgressBar
            {
                Location = new Point(30, 250),
                Size = new Size(500, 25),
                Value = Math.Min((int)rate, 100)
            };

            mainContent.Controls.Add(progress);

            CreateChart(completed, pending);
        }

        private void AddCard(string title, string value, Color color, int x)
        {
            Panel card = new Panel
            {
                Location = new Point(30 + x, 80),
                Size = new Size(200, 120),
                BackColor = Color.FromArgb(45, 35, 65)
            };

            Label t = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Location = new Point(10, 10)
            };

            Label v = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(10, 40)
            };

            // hover glow
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(65, 50, 95);
            card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(45, 35, 65);

            card.Controls.Add(t);
            card.Controls.Add(v);
            mainContent.Controls.Add(card);
        }

        private void CreateChart(int completed, int pending)
        {
            Chart chart = new Chart
            {
                Location = new Point(600, 80),
                Size = new Size(300, 250)
            };

            chart.ChartAreas.Add(new ChartArea());

            Series s = new Series
            {
                ChartType = SeriesChartType.Doughnut
            };

            s.Points.AddXY("Done", completed);
            s.Points.AddXY("Pending", pending);

            chart.Series.Add(s);
            mainContent.Controls.Add(chart);
        }

        private void HandleMenu(string item)
        {
            switch (item)
            {
                case "Dashboard":
                    LoadDashboard();
                    break;

                case "Tasks":
                    new TaskForm(userId).ShowDialog();
                    break;

                case "Mood":
                    MessageBox.Show("Mood tracker coming 💜");
                    break;

                case "Logout":
                    Application.Exit();
                    break;
            }
        }
    }
}
