using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("alergia")]
    public partial class Alergia
    {
        [Key]
        [Column("AlerId")]
        public Guid AlerId { get; set; }

        [Required]
        [Column("AlerNombre")]
        [StringLength(100)]
        public string AlerNombre { get; set; }

        [Required]
        [Column("AlerGravedad")]
        [StringLength(50)]
        public string AlerGravedad { get; set; }

        [JsonIgnore] // Evita el bucle infinito
        [InverseProperty("AluAlerAler")]
        public virtual ICollection<AlumnoAlergia> AlumnoAlergia { get; set; }
    }
}
