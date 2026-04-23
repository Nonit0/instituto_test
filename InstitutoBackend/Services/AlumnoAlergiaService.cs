using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IAlumnoAlergiaService
    {
        List<AlumnoAlergia> ObtenerTodos();
        AlumnoAlergia ObtenerPorId(Guid alumnoId, Guid alergiaId);
        AlumnoAlergia Crear(AlumnoAlergia alumnoAlergia);
        AlumnoAlergia Actualizar(Guid alumnoId, Guid alergiaId, AlumnoAlergia alumnoAlergiaActualizada);
        bool Eliminar(Guid alumnoId, Guid alergiaId);
        bool Existe(Guid alumnoId, Guid alergiaId);
    }

    public class AlumnoAlergiaService : IAlumnoAlergiaService
    {
        private readonly colegioDbContext _context;

        public AlumnoAlergiaService(colegioDbContext context)
        {
            _context = context;
        }

        public List<AlumnoAlergia> ObtenerTodos()
        {
            return _context.AlumnoAlergia.ToList();
        }

        public AlumnoAlergia ObtenerPorId(Guid alumnoId, Guid alergiaId)
        {
            return _context.AlumnoAlergia.Find(alumnoId, alergiaId);
        }

        public AlumnoAlergia Crear(AlumnoAlergia alumnoAlergia)
        {
            _context.AlumnoAlergia.Add(alumnoAlergia);
            _context.SaveChanges();
            return alumnoAlergia;
        }

        public AlumnoAlergia Actualizar(Guid alumnoId, Guid alergiaId, AlumnoAlergia alumnoAlergiaActualizada)
        {
            var entidad = _context.AlumnoAlergia.Find(alumnoId, alergiaId);
            if (entidad == null) return null;

            entidad.AluAlerProtocolo = alumnoAlergiaActualizada.AluAlerProtocolo;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid alumnoId, Guid alergiaId)
        {
            var alumnoAlergia = _context.AlumnoAlergia.Find(alumnoId, alergiaId);
            if (alumnoAlergia == null) return false;

            _context.AlumnoAlergia.Remove(alumnoAlergia);
            _context.SaveChanges();
            return true;
        }

        public bool Existe(Guid alumnoId, Guid alergiaId)
        {
            return _context.AlumnoAlergia.Any(aa => aa.AluAlerAlumnoId == alumnoId && aa.AluAlerAlerId == alergiaId);
        }
    }
}
