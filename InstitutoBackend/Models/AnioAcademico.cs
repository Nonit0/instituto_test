using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("anio_academico")]
    public partial class AnioAcademico
    {
        [Key]
        [Column("AnioAcdId")]
        public Guid AnioAcdId { get; set; }

        [Required]
        [Column("AnioAcdNombre")]
        [StringLength(20)]
        public string AnioAcdNombre { get; set; }

        [Column("AnioAcdFechaInicio", TypeName = "date")]
        public DateTime AnioAcdFechaInicio { get; set; }

        [Column("AnioAcdFechaFin", TypeName = "date")]
        public DateTime AnioAcdFechaFin { get; set; }

        [InverseProperty("GruAnioAcd")]
        public virtual ICollection<Grupo> Grupo { get; set; }
    }
}
