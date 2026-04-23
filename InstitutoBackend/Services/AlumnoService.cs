using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IAlumnoService
    {
        List<Alumno> ObtenerTodos();
        Alumno ObtenerPorId(Guid id);
        Alumno Crear(Alumno alumno);
        Alumno Actualizar(Guid id, Alumno alumnoActualizado);
        bool Eliminar(Guid id);
        bool ExisteDni(string dni, Guid? idExcluir = null);
        bool AsignarPadre(Guid alumnoId, Guid padreId);
        bool RemoverPadre(Guid alumnoId, Guid padreId);
    }

    public class AlumnoService : IAlumnoService
    {
        private readonly colegioDbContext _context;

        public AlumnoService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Alumno> ObtenerTodos()
        {
            return _context.Alumno.ToList();
        }

        public Alumno ObtenerPorId(Guid id)
        {
            return _context.Alumno.Find(id);
        }

        public Alumno Crear(Alumno alumno)
        {
            if (alumno.AluId == Guid.Empty) alumno.AluId = Guid.NewGuid();

            _context.Alumno.Add(alumno);
            _context.SaveChanges();
            return alumno;
        }

        public Alumno Actualizar(Guid id, Alumno alumnoActualizado)
        {
            var entidad = _context.Alumno.Find(id);
            if (entidad == null) return null;

            entidad.AluDni = alumnoActualizado.AluDni;
            entidad.AluNombre = alumnoActualizado.AluNombre;
            entidad.AluApellidos = alumnoActualizado.AluApellidos;
            entidad.AluFechaNacimiento = alumnoActualizado.AluFechaNacimiento;
            entidad.ContactoPrincipalId = alumnoActualizado.ContactoPrincipalId;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var alumno = _context.Alumno.Find(id);
            if (alumno == null) return false;

            _context.Alumno.Remove(alumno);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteDni(string dni, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.Alumno.Any(a => a.AluDni == dni && a.AluId != idExcluir.Value);
            }
            return _context.Alumno.Any(a => a.AluDni == dni);
        }

        public bool AsignarPadre(Guid alumnoId, Guid padreId)
        {
            var alumnoExiste = _context.Alumno.Any(a => a.AluId == alumnoId);
            var padreExiste = _context.PadreTutor.Any(p => p.PadId == padreId);

            if (!alumnoExiste || !padreExiste) return false;

            // Comprobar si ya existe la relación
            var existeRelacion = _context.AlumnoPadre.Any(ap => ap.AluPadAlumnoId == alumnoId && ap.AluPadPadId == padreId);
            if (existeRelacion) return true; // Ya estaba asignado

            var nuevaRelacion = new AlumnoPadre
            {
                AluPadAlumnoId = alumnoId,
                AluPadPadId = padreId
            };

            _context.AlumnoPadre.Add(nuevaRelacion);
            _context.SaveChanges();
            return true;
        }

        public bool RemoverPadre(Guid alumnoId, Guid padreId)
        {
            var relacion = _context.AlumnoPadre.FirstOrDefault(ap => ap.AluPadAlumnoId == alumnoId && ap.AluPadPadId == padreId);
            if (relacion == null) return false;

            _context.AlumnoPadre.Remove(relacion);
            _context.SaveChanges();
            return true;
        }
    }
}
