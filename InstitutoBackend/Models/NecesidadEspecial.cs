using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("necesidad_especial")]
    public partial class NecesidadEspecial
    {
        [Key]
        [Column("NeeId")]
        public Guid NeeId { get; set; }

        [Required]
        [Column("NeeTipo")]
        [StringLength(100)]
        public string NeeTipo { get; set; }

        [Column("NeeRequiereAdaptacion")]
        public bool? NeeRequiereAdaptacion { get; set; }

        [InverseProperty("AluNeeNee")]
        public virtual ICollection<AlumnoNecesidadEspecial> AlumnoNecesidadEspecial { get; set; }
    }
}
