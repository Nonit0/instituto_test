using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("departamento")]
    public partial class Departamento
    {
        [Key]
        [Column("DepId")]
        public Guid DepId { get; set; }

        [Required]
        [Column("DepNombre")]
        [StringLength(100)]
        public string DepNombre { get; set; }

        [InverseProperty("ProfDep")]
        public virtual ICollection<Profesor> Profesor { get; set; }
    }
}
