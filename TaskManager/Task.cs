using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager
{
    internal class Task : IComparable<Task>
    {
        public string Name { get; set; }
        public string Details { get; set; }
        public int Priority { get; set; }
        public DateTime Deadline { get; set; }
        public double Duration { get; set; }

        public int CompareTo(Task other)
        {
            if (other == null) return 1;

            if (this.Priority != other.Priority)
            return other.Priority.CompareTo(this.Priority);

            return this.Deadline.CompareTo(other.Deadline);
        }

    }
}
