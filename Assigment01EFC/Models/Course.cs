using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Course")] 
    internal class Course
    {
        #region Convention 
        #region Prop
        //public int Id { get; set; }
        //public int Duration { get; set; }
        //public string Name { get; set; }
        //public string Description { get; set; }
        //public int Top_ID { get; set; }
        #endregion
        #endregion

        #region DataAnnotations
        [Key] 
        public int Id { get; set; }

        public int Duration { get; set; }

        [Required] 
        [MaxLength(50)] 
        public string? Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [Column("Top_ID")]
        public int Top_ID { get; set; }
        #endregion
    }
}
