using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1.Models
{
    [Table("Course_Inst")]
    internal class Cousre_Inst
    {
        [Key]
        public int ins_ID { get; set; }

        public int Course_ID { get; set; }

        [Required]
        public string evaluate { get; set; } = string.Empty;
    }
}
