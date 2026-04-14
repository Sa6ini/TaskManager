namespace TaskManager
{
    partial class TaskManager
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox_Name = new TextBox();
            button_Add = new Button();
            TaskPriority = new NumericUpDown();
            richTextBox_Details = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            monthCalendar1 = new MonthCalendar();
            num_Duration = new NumericUpDown();
            comboBox_hours = new ComboBox();
            label6 = new Label();
            dataGridTasks = new DataGridView();
            columnName = new DataGridViewTextBoxColumn();
            Details = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Until = new DataGridViewTextBoxColumn();
            Complete = new DataGridViewCheckBoxColumn();
            progressBar1 = new ProgressBar();
            button_Undo = new Button();
            ((System.ComponentModel.ISupportInitialize)TaskPriority).BeginInit();
            ((System.ComponentModel.ISupportInitialize)num_Duration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridTasks).BeginInit();
            SuspendLayout();
            // 
            // textBox_Name
            // 
            textBox_Name.Location = new Point(36, 64);
            textBox_Name.Name = "textBox_Name";
            textBox_Name.Size = new Size(217, 23);
            textBox_Name.TabIndex = 0;
            // 
            // button_Add
            // 
            button_Add.Location = new Point(287, 64);
            button_Add.Name = "button_Add";
            button_Add.Size = new Size(114, 496);
            button_Add.TabIndex = 1;
            button_Add.Text = "Add";
            button_Add.UseVisualStyleBackColor = true;
            button_Add.Click += button_Add_Click;
            // 
            // TaskPriority
            // 
            TaskPriority.Location = new Point(36, 230);
            TaskPriority.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            TaskPriority.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            TaskPriority.Name = "TaskPriority";
            TaskPriority.Size = new Size(120, 23);
            TaskPriority.TabIndex = 2;
            TaskPriority.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // richTextBox_Details
            // 
            richTextBox_Details.Location = new Point(36, 110);
            richTextBox_Details.Name = "richTextBox_Details";
            richTextBox_Details.Size = new Size(217, 96);
            richTextBox_Details.TabIndex = 3;
            richTextBox_Details.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 46);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 4;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 92);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 5;
            label2.Text = "Details:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 212);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 6;
            label3.Text = "Priority:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 275);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 7;
            label4.Text = "Deadline:";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(33, 338);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 9;
            // 
            // num_Duration
            // 
            num_Duration.Location = new Point(36, 537);
            num_Duration.Name = "num_Duration";
            num_Duration.Size = new Size(120, 23);
            num_Duration.TabIndex = 11;
            num_Duration.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // comboBox_hours
            // 
            comboBox_hours.FormattingEnabled = true;
            comboBox_hours.Items.AddRange(new object[] { "0:00", "0:30", "1:00", "1:30", "2:00", "2:30", "3:00", "3:30", "4:00", "4:30", "5:00", "5:30", "6:00", "6:30", "7:00", "7:30", "8:00", "8:30", "9:00", "9:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00", "20:30", "21:00", "21:30", "22:00", "22:30", "23:00", "23:30", "23:59" });
            comboBox_hours.Location = new Point(36, 303);
            comboBox_hours.Name = "comboBox_hours";
            comboBox_hours.Size = new Size(121, 23);
            comboBox_hours.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 519);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 13;
            label6.Text = "Duration:";
            // 
            // dataGridTasks
            // 
            dataGridTasks.AllowUserToOrderColumns = true;
            dataGridTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridTasks.Columns.AddRange(new DataGridViewColumn[] { columnName, Details, Priority, Until, Complete });
            dataGridTasks.Location = new Point(480, 20);
            dataGridTasks.Name = "dataGridTasks";
            dataGridTasks.Size = new Size(553, 514);
            dataGridTasks.TabIndex = 16;
            dataGridTasks.CellValueChanged += dataGridTasks_CellValueChanged;
            dataGridTasks.CurrentCellDirtyStateChanged += dataGridTasks_CurrentCellDirtyStateChanged;
            // 
            // columnName
            // 
            columnName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnName.HeaderText = "Name";
            columnName.Name = "columnName";
            columnName.ReadOnly = true;
            // 
            // Details
            // 
            Details.HeaderText = "Details";
            Details.Name = "Details";
            Details.ReadOnly = true;
            // 
            // Priority
            // 
            Priority.HeaderText = "Priority";
            Priority.Name = "Priority";
            Priority.ReadOnly = true;
            // 
            // Until
            // 
            Until.HeaderText = "Until";
            Until.Name = "Until";
            Until.ReadOnly = true;
            // 
            // Complete
            // 
            Complete.HeaderText = "Complete";
            Complete.Name = "Complete";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(480, 540);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(553, 23);
            progressBar1.TabIndex = 17;
            // 
            // button_Undo
            // 
            button_Undo.Location = new Point(287, 20);
            button_Undo.Name = "button_Undo";
            button_Undo.Size = new Size(114, 23);
            button_Undo.TabIndex = 18;
            button_Undo.Text = "Undo";
            button_Undo.UseVisualStyleBackColor = true;
            button_Undo.Click += button_Undo_Click;
            // 
            // TaskManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 602);
            Controls.Add(button_Undo);
            Controls.Add(progressBar1);
            Controls.Add(dataGridTasks);
            Controls.Add(label6);
            Controls.Add(comboBox_hours);
            Controls.Add(num_Duration);
            Controls.Add(monthCalendar1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(richTextBox_Details);
            Controls.Add(TaskPriority);
            Controls.Add(button_Add);
            Controls.Add(textBox_Name);
            Name = "TaskManager";
            Text = "Task Manager";
            ((System.ComponentModel.ISupportInitialize)TaskPriority).EndInit();
            ((System.ComponentModel.ISupportInitialize)num_Duration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox_Name;
        private Button button_Add;
        private NumericUpDown TaskPriority;
        private RichTextBox richTextBox_Details;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private MonthCalendar monthCalendar1;
        private NumericUpDown num_Duration;
        private ComboBox comboBox_hours;
        private Label label6;
        private DataGridView dataGridTasks;
        private ProgressBar progressBar1;
        private DataGridViewTextBoxColumn columnName;
        private DataGridViewTextBoxColumn Details;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Until;
        private DataGridViewCheckBoxColumn Complete;
        private Button button_Undo;
    }
}
