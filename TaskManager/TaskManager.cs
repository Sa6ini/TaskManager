using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TaskManager
{
    public partial class TaskManager : Form
    {
        List<Task> allTasks = new List<Task>();
        Stack<List<Task>> undoStack = new Stack<List<Task>>();

        public TaskManager()
        {
            InitializeComponent();
            AddPremadeTasks();
            UpdateGrid();
        }

        private void SaveState()
        {
            var snapshot = allTasks.Select(t => new Task
            {
                Name = t.Name,
                Details = t.Details,
                Priority = t.Priority,
                Deadline = t.Deadline,
                Duration = t.Duration,
                IsComplete = t.IsComplete
            }).ToList();

            undoStack.Push(snapshot);
        }

        private void button_Undo_Click(object sender, EventArgs e)
        {
            if (undoStack.Count > 0)
            {
                allTasks = undoStack.Pop();
                UpdateGrid();
            }
            else
            {
                MessageBox.Show("Nothing to undo!");
            }
        }

        private void UpdateGrid()
        {
            allTasks = allTasks
                .OrderBy(t => t.IsComplete)
                .ThenBy(t => t.Deadline)
                .ThenByDescending(t => t.Priority)
                .ToList();

            dataGridTasks.Rows.Clear();
            foreach (var task in allTasks)
            {
                dataGridTasks.Rows.Add(
                    task.Name,
                    task.Details,
                    task.Priority,
                    task.Deadline.ToString("dd.MM HH:mm"),
                    task.IsComplete
                );
            }

            UpdateProgressBar();
        }

        private void UpdateProgressBar()
        {
            if (allTasks.Count == 0)
            {
                progressBar1.Value = 0;
                return;
            }

            int completedCount = allTasks.Count(t => t.IsComplete);
            int percentage = (int)((double)completedCount / allTasks.Count * 100);
            progressBar1.Value = percentage;
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            SaveState();

            Task newTask = new Task();
            newTask.Name = textBox_Name.Text;
            newTask.Details = richTextBox_Details.Text;
            newTask.Priority = (int)TaskPriority.Value;
            newTask.IsComplete = false;

            int hours = 23, minutes = 59;
            if (comboBox_hours.SelectedItem != null)
            {
                string[] parts = comboBox_hours.SelectedItem.ToString().Split(':');
                if (parts.Length == 2)
                {
                    int.TryParse(parts[0], out hours);
                    int.TryParse(parts[1], out minutes);
                }
            }

            newTask.Deadline = new DateTime(
                monthCalendar1.SelectionStart.Year,
                monthCalendar1.SelectionStart.Month,
                monthCalendar1.SelectionStart.Day,
                hours,
                minutes,
                0
            );

            newTask.Duration = (double)num_Duration.Value;

            allTasks.Add(newTask);
            UpdateGrid();
            ClearInputs();
        }

        private void dataGridTasks_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex >= 0 && e.RowIndex < allTasks.Count)
            {
                SaveState();
                allTasks[e.RowIndex].IsComplete = (bool)dataGridTasks.Rows[e.RowIndex].Cells[4].Value;
                UpdateGrid();
            }
        }

        private void dataGridTasks_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridTasks.IsCurrentCellDirty)
            {
                dataGridTasks.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void ClearInputs()
        {
            textBox_Name.Clear();
            richTextBox_Details.Clear();
            comboBox_hours.SelectedIndex = -1;
            monthCalendar1.SetDate(DateTime.Now);
            TaskPriority.Value = 1;
            num_Duration.Value = 1;
        }

        private void AddPremadeTasks()
        {
            allTasks.Add(new Task
            {
                Name = "Project Deadline",
                Details = "Finish the C# Task Manager",
                Priority = 10,
                Deadline = DateTime.Now.AddDays(1),
                IsComplete = false
            });

            allTasks.Add(new Task
            {
                Name = "Groceries",
                Details = "Buy milk, eggs, and bread",
                Priority = 5,
                Deadline = DateTime.Now.AddHours(2),
                IsComplete = false
            });

            allTasks.Add(new Task
            {
                Name = "Gym",
                Details = "Leg day session",
                Priority = 2,
                Deadline = DateTime.Now.AddDays(2),
                IsComplete = true
            });
        }
    }
}