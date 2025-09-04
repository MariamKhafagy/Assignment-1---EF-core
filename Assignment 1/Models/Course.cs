using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1.Models
{
    internal class Course
    {
        //Fluent API 
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int Top_ID { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
