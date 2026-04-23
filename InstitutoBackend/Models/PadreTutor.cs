using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("padre_tutor")]
    public partial class PadreTutor
    {
        [Key]
        [Column("PadId")]
        public Guid PadId { get; set; }

        [Required]
        [Column("PadDni")]
        [StringLength(15)]
        public string PadDni { get; set; }

        [Required]
        [Column("PadNombre")]
        [StringLength(100)]
        public string PadNombre { get; set; }

        [Required]
        [Column("PadApellidos")]
        [StringLength(150)]
        public string PadApellidos { get; set; }

        [Required]
        [Column("PadTelefono")]
        [StringLength(20)]
        public string PadTelefono { get; set; }

        [Column("PadEmail")]
        [StringLength(100)]
        public string PadEmail { get; set; }

        [InverseProperty("ContactoPrincipal")]
        public virtual ICollection<Alumno> Alumno { get; set; }

        [InverseProperty("AluPadPad")]
        public virtual ICollection<AlumnoPadre> AlumnoPadre { get; set; }
    }
}
