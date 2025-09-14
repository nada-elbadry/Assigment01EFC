using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Student")]
    internal class Student
    {
        #region Convention
        #region Prop
        //public int Id { get; set; }
        //public int Dep_Id { get; set; }
        //public string FName { get; set; }
        //public string LName { get; set; }
        //public string Address { get; set; }
        //public int Age { get; set; }
        #endregion 
        #endregion

        #region DataAnnotations
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public int Dep_Id { get; set; }
        public string? FName { get; set; }

        [Required, MaxLength(50)]
        public string? LName { get; set; }

        public string? Address { get; set; }

        public int Age { get; set; }

        #endregion

    }
}
