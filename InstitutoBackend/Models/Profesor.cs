using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("profesor")]
    public partial class Profesor
    {
        [Key]
        [Column("ProfId")]
        public Guid ProfId { get; set; }

        [Column("ProfDepId")]
        public Guid? ProfDepId { get; set; }

        [Required]
        [Column("ProfDni")]
        [StringLength(15)]
        public string ProfDni { get; set; }

        [Required]
        [Column("ProfNombre")]
        [StringLength(100)]
        public string ProfNombre { get; set; }

        [Required]
        [Column("ProfApellidos")]
        [StringLength(150)]
        public string ProfApellidos { get; set; }

        [ForeignKey(nameof(ProfDepId))]
        [InverseProperty("Profesor")]
        public virtual Departamento ProfDep { get; set; }
    }
}
