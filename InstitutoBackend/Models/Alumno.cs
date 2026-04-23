using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("alumno")]
    public partial class Alumno
    {
        [Key]
        [Column("AluId")]
        public Guid AluId { get; set; }

        [Column("AluDni")]
        [StringLength(15)]
        public string AluDni { get; set; }

        [Required]
        [Column("AluNombre")]
        [StringLength(100)]
        public string AluNombre { get; set; }

        [Required]
        [Column("AluApellidos")]
        [StringLength(150)]
        public string AluApellidos { get; set; }

        [Column("AluFechaNacimiento", TypeName = "date")]
        public DateTime AluFechaNacimiento { get; set; }

        [Column("ContactoPrincipalId")]
        public Guid ContactoPrincipalId { get; set; }

        [ForeignKey(nameof(ContactoPrincipalId))]
        [InverseProperty("Alumno")]
        public virtual PadreTutor ContactoPrincipal { get; set; }

        [InverseProperty("AluAlerAlumno")]
        public virtual ICollection<AlumnoAlergia> AlumnoAlergia { get; set; }

        [InverseProperty("AluNeeAlumno")]
        public virtual ICollection<AlumnoNecesidadEspecial> AlumnoNecesidadEspecial { get; set; }

        [InverseProperty("AluPadAlumno")]
        public virtual ICollection<AlumnoPadre> AlumnoPadre { get; set; }

        [InverseProperty("MatAlu")]
        public virtual ICollection<Matricula> Matricula { get; set; }
    }
}
