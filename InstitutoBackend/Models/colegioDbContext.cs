using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace InstitutoBackend.Models
{
    public partial class colegioDbContext : DbContext
    {
        public colegioDbContext()
        {
        }

        public colegioDbContext(DbContextOptions<colegioDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Alergia> Alergia { get; set; }
        public virtual DbSet<Alumno> Alumno { get; set; }
        public virtual DbSet<AlumnoAlergia> AlumnoAlergia { get; set; }
        public virtual DbSet<AlumnoNecesidadEspecial> AlumnoNecesidadEspecial { get; set; }
        public virtual DbSet<AlumnoPadre> AlumnoPadre { get; set; }
        public virtual DbSet<AnioAcademico> AnioAcademico { get; set; }
        public virtual DbSet<Curso> Curso { get; set; }
        public virtual DbSet<Departamento> Departamento { get; set; }
        public virtual DbSet<Grupo> Grupo { get; set; }
        public virtual DbSet<Matricula> Matricula { get; set; }
        public virtual DbSet<NecesidadEspecial> NecesidadEspecial { get; set; }
        public virtual DbSet<PadreTutor> PadreTutor { get; set; }
        public virtual DbSet<Profesor> Profesor { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
//                optionsBuilder.UseMySql("server=localhost;database=colegio_db;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_general_ci");

            modelBuilder.Entity<Alergia>(entity =>
            {
                entity.HasIndex(e => e.AlerNombre, "AlerNombre")
                    .IsUnique();
            });

            modelBuilder.Entity<Alumno>(entity =>
            {
                entity.HasIndex(e => e.AluDni, "AluDni")
                    .IsUnique();

                entity.HasIndex(e => e.ContactoPrincipalId, "fk_alu_contacto_princ");

                entity.HasIndex(e => new { e.AluApellidos, e.AluNombre }, "idx_alumno_nombre");

                entity.HasOne(d => d.ContactoPrincipal)
                    .WithMany(p => p.Alumno)
                    .HasForeignKey(d => d.ContactoPrincipalId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_alu_contacto_princ");
            });

            modelBuilder.Entity<AlumnoAlergia>(entity =>
            {
                entity.HasKey(e => new { e.AluAlerAlumnoId, e.AluAlerAlerId })
                    .HasName("PRIMARY")
                    .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

                entity.HasIndex(e => e.AluAlerAlerId, "fk_aa_alergia");

                entity.HasOne(d => d.AluAlerAler)
                    .WithMany(p => p.AlumnoAlergia)
                    .HasForeignKey(d => d.AluAlerAlerId)
                    .HasConstraintName("fk_aa_alergia");

                entity.HasOne(d => d.AluAlerAlumno)
                    .WithMany(p => p.AlumnoAlergia)
                    .HasForeignKey(d => d.AluAlerAlumnoId)
                    .HasConstraintName("fk_aa_alumno");
            });

            modelBuilder.Entity<AlumnoNecesidadEspecial>(entity =>
            {
                entity.HasKey(e => new { e.AluNeeAlumnoId, e.AluNeeNeeId })
                    .HasName("PRIMARY")
                    .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

                entity.HasIndex(e => e.AluNeeNeeId, "fk_ane_necesidad");

                entity.HasOne(d => d.AluNeeAlumno)
                    .WithMany(p => p.AlumnoNecesidadEspecial)
                    .HasForeignKey(d => d.AluNeeAlumnoId)
                    .HasConstraintName("fk_ane_alumno");

                entity.HasOne(d => d.AluNeeNee)
                    .WithMany(p => p.AlumnoNecesidadEspecial)
                    .HasForeignKey(d => d.AluNeeNeeId)
                    .HasConstraintName("fk_ane_necesidad");
            });

            modelBuilder.Entity<AlumnoPadre>(entity =>
            {
                entity.HasKey(e => new { e.AluPadAlumnoId, e.AluPadPadId })
                    .HasName("PRIMARY")
                    .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

                entity.HasIndex(e => e.AluPadPadId, "fk_ap_padre");

                entity.HasOne(d => d.AluPadAlumno)
                    .WithMany(p => p.AlumnoPadre)
                    .HasForeignKey(d => d.AluPadAlumnoId)
                    .HasConstraintName("fk_ap_alumno");

                entity.HasOne(d => d.AluPadPad)
                    .WithMany(p => p.AlumnoPadre)
                    .HasForeignKey(d => d.AluPadPadId)
                    .HasConstraintName("fk_ap_padre");
            });

            modelBuilder.Entity<AnioAcademico>(entity =>
            {
                entity.HasIndex(e => e.AnioAcdNombre, "AnioAcdNombre")
                    .IsUnique();
            });

            modelBuilder.Entity<Curso>(entity =>
            {
                entity.HasIndex(e => e.CurNivel, "CurNivel")
                    .IsUnique();
            });

            modelBuilder.Entity<Departamento>(entity =>
            {
                entity.HasIndex(e => e.DepNombre, "DepNombre")
                    .IsUnique();
            });

            modelBuilder.Entity<Grupo>(entity =>
            {
                entity.HasIndex(e => new { e.GruCurId, e.GruAnioAcdId, e.GruIdentificador }, "GruCurId")
                    .IsUnique();

                entity.HasIndex(e => e.GruAnioAcdId, "fk_grupo_anio");

                entity.HasOne(d => d.GruAnioAcd)
                    .WithMany(p => p.Grupo)
                    .HasForeignKey(d => d.GruAnioAcdId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_grupo_anio");

                entity.HasOne(d => d.GruCur)
                    .WithMany(p => p.Grupo)
                    .HasForeignKey(d => d.GruCurId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_grupo_curso");
            });

            modelBuilder.Entity<Matricula>(entity =>
            {
                entity.HasIndex(e => e.MatAluId, "idx_matriculas_alumno");

                entity.HasIndex(e => e.MatGruId, "idx_matriculas_grupo");

                entity.HasIndex(e => new { e.MatAluId, e.MatGruId }, "uq_alumno_grupo")
                    .IsUnique();

                entity.HasOne(d => d.MatAlu)
                    .WithMany(p => p.Matricula)
                    .HasForeignKey(d => d.MatAluId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_mat_alumno");

                entity.HasOne(d => d.MatGru)
                    .WithMany(p => p.Matricula)
                    .HasForeignKey(d => d.MatGruId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_mat_grupo");
            });

            modelBuilder.Entity<NecesidadEspecial>(entity =>
            {
                entity.HasIndex(e => e.NeeTipo, "NeeTipo")
                    .IsUnique();

                entity.Property(e => e.NeeRequiereAdaptacion).HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<PadreTutor>(entity =>
            {
                entity.HasIndex(e => e.PadDni, "PadDni")
                    .IsUnique();
            });

            modelBuilder.Entity<Profesor>(entity =>
            {
                entity.HasIndex(e => e.ProfDni, "ProfDni")
                    .IsUnique();

                entity.HasIndex(e => e.ProfDepId, "fk_prof_depto");

                entity.HasOne(d => d.ProfDep)
                    .WithMany(p => p.Profesor)
                    .HasForeignKey(d => d.ProfDepId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("fk_prof_depto");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
