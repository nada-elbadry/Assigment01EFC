using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Instructor")]
    internal class Instructor
    {
        #region Convention
        #region Prop
        //public int Id { get; set; }
        //public int Dept_ID { get; set; }
        //public string? Name { get; set; }
        //public string? Address { get; set; }
        //public decimal Salary { get; set; }
        //public decimal HourRate { get; set; }
        //public decimal Bouns { get; set; }
       
        #endregion
        #endregion

        #region DataAnnotations
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string? Name { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        public string? Address { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal HourRate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Bouns { get; set; }

        public int Dept_ID { get; set; }
        #endregion
    }
}
