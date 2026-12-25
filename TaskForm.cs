using System;
using System.Drawing;
using System.Windows.Forms;
using AcademicCommandCenter.BusinessLogic;
using AcademicCommandCenter.Models;

namespace AcademicCommandCenter.Presentation
{
    public class TaskForm : Form
    {
        private TaskService taskService = new TaskService();
        private int userId = 1; // replace later with login user

        TextBox txtTitle;
        ComboBox cmbPriority;
        DataGridView grid;
        Button btnAdd;
        Button btnComplete;

        public TaskForm()
        {
            this.Text = "✨ Task Manager";
            this.Size = new Size(1000, 650);
            this.BackColor = Color.FromArgb(18, 12, 30);
            this.StartPosition = FormStartPosition.CenterScreen;

            BuildUI();
            LoadTasks();
        }

        private void BuildUI()
        {
            Label title = new Label()
            {
                Text = "My Tasks",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(30, 20),
                AutoSize = true
            };

            txtTitle = new TextBox()
            {
                PlaceholderText = "Enter task...",
                Location = new Point(30, 80),
                Width = 250
            };

            cmbPriority = new ComboBox()
            {
                Location = new Point(300, 80),
                Width = 120
            };
            cmbPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });

            btnAdd = new Button()
            {
                Text = "➕ Add",
                Location = new Point(450, 78),
                Width = 100,
                BackColor = Color.MediumPurple,
                ForeColor = Color.White
            };

            btnComplete = new Button()
            {
                Text = "✔ Complete",
                Location = new Point(570, 78),
                Width = 120,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White
            };

            grid = new DataGridView()
            {
                Location = new Point(30, 130),
                Size = new Size(900, 450),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnAdd.Click += BtnAdd_Click;
            btnComplete.Click += BtnComplete_Click;

            this.Controls.Add(title);
            this.Controls.Add(txtTitle);
            this.Controls.Add(cmbPriority);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnComplete);
            this.Controls.Add(grid);
        }

        private void LoadTasks()
        {
            grid.DataSource = taskService.GetTasks(userId);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            taskService.AddTask(userId, txtTitle.Text, cmbPriority.Text);
            LoadTasks();
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            int id = (int)grid.CurrentRow.Cells["TaskID"].Value;
            taskService.CompleteTask(id);
            LoadTasks();
        }
    }
}