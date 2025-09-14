using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Course_Inst")]
    internal class Course_Inst
    {
        #region Convention
        #region Prop
        //public int inst_ID { get; set; }
        //public int Id { get; set; }
        //public int Course_ID { get; set; }
        //public int evaluate { get; set; }
        #endregion
        #endregion

        #region DataAnnotations
        [Key] 
        public int Id { get; set; }

        public int inst_ID { get; set; }
        public int evaluate { get; set; }
        public int Course_ID { get; set; }
        #endregion
    }
}
