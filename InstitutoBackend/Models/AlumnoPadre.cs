using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("alumno_padre")]
    public partial class AlumnoPadre
    {
        [Column("AluPadAlumnoId")]
        public Guid AluPadAlumnoId { get; set; }

        [Column("AluPadPadId")]
        public Guid AluPadPadId { get; set; }

        [ForeignKey(nameof(AluPadAlumnoId))]
        [InverseProperty("AlumnoPadre")]
        public virtual Alumno AluPadAlumno { get; set; }

        [ForeignKey(nameof(AluPadPadId))]
        [InverseProperty("AlumnoPadre")]
        public virtual PadreTutor AluPadPad { get; set; }
    }
}
