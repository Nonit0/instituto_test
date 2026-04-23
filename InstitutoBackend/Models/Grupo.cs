using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace InstitutoBackend.Models
{
    [Table("grupo")]
    public partial class Grupo
    {
        [Key]
        [Column("GruId")]
        public Guid GruId { get; set; }

        [Column("GruCurId")]
        public Guid GruCurId { get; set; }

        [Column("GruAnioAcdId")]
        public Guid GruAnioAcdId { get; set; }

        [Required]
        [Column("GruIdentificador")]
        [StringLength(15)]
        public string GruIdentificador { get; set; }

        [ForeignKey(nameof(GruAnioAcdId))]
        [InverseProperty("Grupo")]
        public virtual AnioAcademico GruAnioAcd { get; set; }

        [ForeignKey(nameof(GruCurId))]
        [InverseProperty("Grupo")]
        public virtual Curso GruCur { get; set; }

        [InverseProperty("MatGru")]
        public virtual ICollection<Matricula> Matricula { get; set; }
    }
}
