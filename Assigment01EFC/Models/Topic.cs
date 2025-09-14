using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01.Models
{
    [Table("Topic")]
    internal class Topic
    {
        #region Convention


        #region Prop
        //public int Id { get; set; }
        //public string Name { get; set; }
        #endregion


        #endregion

        #region DataAnnotations
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string? Name { get; set; }
        #endregion
    }
}
