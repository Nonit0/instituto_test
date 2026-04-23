using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("alumno_necesidad_especial")]
    public partial class AlumnoNecesidadEspecial
    {
        [Column("AluNeeAlumnoId")]
        public Guid AluNeeAlumnoId { get; set; }

        [Column("AluNeeNeeId")]
        public Guid AluNeeNeeId { get; set; }

        [Column("AluNeeObservaciones", TypeName = "text")]
        public string AluNeeObservaciones { get; set; }

        [ForeignKey(nameof(AluNeeAlumnoId))]
        [InverseProperty("AlumnoNecesidadEspecial")]
        public virtual Alumno AluNeeAlumno { get; set; }

        [ForeignKey(nameof(AluNeeNeeId))]
        [InverseProperty("AlumnoNecesidadEspecial")]
        public virtual NecesidadEspecial AluNeeNee { get; set; }
    }
}
