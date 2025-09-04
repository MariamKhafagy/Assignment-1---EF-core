using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1.Models
{
    [Table("Department")]
    internal class Department
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int Ins_ID { get; set; }

        [Column(TypeName = "date")]
        public DateTime HiringDate { get; set; } = DateTime.Now;
    }
}
