using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Stud_Course")]
    internal class Stud_Course
    {
        #region Convention
        #region prop
        //public int stud_ID { get; set; }
        //public int Id { get; set; }
        //public double Grade { get; set; }
        //public int Course_ID { get; set; }
        #endregion


        #endregion

        #region DataAnnotations
        [Key]
        public int Id { get; set; }

        public int stud_ID { get; set; }
        public int Course_ID { get; set; }
        public double Grade { get; set; }
        #endregion
    }
}
