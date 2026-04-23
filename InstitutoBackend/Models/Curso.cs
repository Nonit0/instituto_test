using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("curso")]
    public partial class Curso
    {
        [Key]
        [Column("CurId")]
        public Guid CurId { get; set; }

        [Required]
        [Column("CurNivel")]
        [StringLength(50)]
        public string CurNivel { get; set; }

        [InverseProperty("GruCur")]
        public virtual ICollection<Grupo> Grupo { get; set; }
    }
}
