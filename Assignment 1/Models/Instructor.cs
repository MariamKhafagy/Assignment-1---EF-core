using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1.Models
{
    [Table("Instructor")]
    internal class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public decimal Bouns { get; set; } = 0m;

        [Column(TypeName = "money")]
        public decimal Salary { get; set; } = 0m;

        [MaxLength(200)]
        public string Adress { get; set; } = string.Empty;

        public decimal HourRate { get; set; } = 0m;

        public int Dept_ID { get; set; }
    }
}
