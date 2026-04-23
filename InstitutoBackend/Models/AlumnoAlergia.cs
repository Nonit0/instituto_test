using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("alumno_alergia")]
    public partial class AlumnoAlergia
    {
        [Column("AluAlerAlumnoId")]
        public Guid AluAlerAlumnoId { get; set; }

        [Column("AluAlerAlerId")]
        public Guid AluAlerAlerId { get; set; }

        [Column("AluAlerProtocolo", TypeName = "text")]
        public string AluAlerProtocolo { get; set; }

        [ForeignKey(nameof(AluAlerAlerId))]
        [InverseProperty("AlumnoAlergia")]
        public virtual Alergia AluAlerAler { get; set; }

        [ForeignKey(nameof(AluAlerAlumnoId))]
        [InverseProperty("AlumnoAlergia")]
        public virtual Alumno AluAlerAlumno { get; set; }
    }
}
