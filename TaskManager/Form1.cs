using System;
namespace TaskManager
{
    public partial class TaskManager : Form
    {
        List<Task> allTasks = new List<Task>();
        public TaskManager()
        {
            InitializeComponent();
            timer1.Start();
        }
        private void UpdateGrid()
        {
            dataGridTasks.Rows.Clear();
            foreach (var task in allTasks)
            {
                dataGridTasks.Rows.Add(task.Name, task.Details, task.Priority, task.Deadline.ToString("dd.MM HH:mm"), false);
            }
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            Task newTask = new Task();
            newTask.Name = textBox_Name.Text;
            newTask.Details = richTextBox_Details.Text;
            newTask.Priority = (int)TaskPriority.Value;
            int hours, minutes;
            if (comboBox_hours.SelectedItem == null)
            {
                hours = 23;
                minutes = 59;
            }
            else
            {
                string selectedTime = comboBox_hours.SelectedItem.ToString();
                string[] parts = selectedTime.Split(':');
                hours = int.Parse(parts[0]);
                minutes = int.Parse(parts[1]);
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
            allTasks.Sort();
            UpdateGrid();

            textBox_Name.Clear();
            richTextBox_Details.Clear();
            comboBox_hours.SelectedItem = null;
            monthCalendar1.SetDate(DateTime.Now);
            TaskPriority.Value = 1;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            allTasks.Sort();
            UpdateGrid();
        }
    }
}
