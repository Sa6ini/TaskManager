using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager
{
    internal class Task
    {
        public string Name { get; set; }
        public string Details { get; set; }
        public int Priority { get; set; }
        public DateTime Deadline { get; set; }
        public double Duration { get; set; }
        public bool IsComplete { get; set; }

    }
}
