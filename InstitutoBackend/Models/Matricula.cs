using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("matricula")]
    public partial class Matricula
    {
        [Key]
        [Column("MatId")]
        public Guid MatId { get; set; }

        [Column("MatAluId")]
        public Guid MatAluId { get; set; }

        [Column("MatGruId")]
        public Guid MatGruId { get; set; }

        [Column("MatFechaInscripcion", TypeName = "date")]
        public DateTime MatFechaInscripcion { get; set; }

        [Column("MatEsRepetidor")]
        public bool MatEsRepetidor { get; set; }

        [ForeignKey(nameof(MatAluId))]
        [InverseProperty("Matricula")]
        public virtual Alumno MatAlu { get; set; }

        [ForeignKey(nameof(MatGruId))]
        [InverseProperty("Matricula")]
        public virtual Grupo MatGru { get; set; }
    }
}
