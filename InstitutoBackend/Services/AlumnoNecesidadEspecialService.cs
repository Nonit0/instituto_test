using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IAlumnoNecesidadEspecialService
    {
        List<AlumnoNecesidadEspecial> ObtenerTodos();
        AlumnoNecesidadEspecial ObtenerPorId(Guid alumnoId, Guid necesidadId);
        AlumnoNecesidadEspecial Crear(AlumnoNecesidadEspecial alumnoNecesidad);
        AlumnoNecesidadEspecial Actualizar(Guid alumnoId, Guid necesidadId, AlumnoNecesidadEspecial alumnoNecesidadActualizada);
        bool Eliminar(Guid alumnoId, Guid necesidadId);
        bool Existe(Guid alumnoId, Guid necesidadId);
    }

    public class AlumnoNecesidadEspecialService : IAlumnoNecesidadEspecialService
    {
        private readonly colegioDbContext _context;

        public AlumnoNecesidadEspecialService(colegioDbContext context)
        {
            _context = context;
        }

        public List<AlumnoNecesidadEspecial> ObtenerTodos()
        {
            return _context.AlumnoNecesidadEspecial.ToList();
        }

        public AlumnoNecesidadEspecial ObtenerPorId(Guid alumnoId, Guid necesidadId)
        {
            return _context.AlumnoNecesidadEspecial.Find(alumnoId, necesidadId);
        }

        public AlumnoNecesidadEspecial Crear(AlumnoNecesidadEspecial alumnoNecesidad)
        {
            _context.AlumnoNecesidadEspecial.Add(alumnoNecesidad);
            _context.SaveChanges();
            return alumnoNecesidad;
        }

        public AlumnoNecesidadEspecial Actualizar(Guid alumnoId, Guid necesidadId, AlumnoNecesidadEspecial alumnoNecesidadActualizada)
        {
            var entidad = _context.AlumnoNecesidadEspecial.Find(alumnoId, necesidadId);
            if (entidad == null) return null;

            entidad.AluNeeObservaciones = alumnoNecesidadActualizada.AluNeeObservaciones;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid alumnoId, Guid necesidadId)
        {
            var alumnoNecesidad = _context.AlumnoNecesidadEspecial.Find(alumnoId, necesidadId);
            if (alumnoNecesidad == null) return false;

            _context.AlumnoNecesidadEspecial.Remove(alumnoNecesidad);
            _context.SaveChanges();
            return true;
        }

        public bool Existe(Guid alumnoId, Guid necesidadId)
        {
            return _context.AlumnoNecesidadEspecial.Any(an => an.AluNeeAlumnoId == alumnoId && an.AluNeeNeeId == necesidadId);
        }
    }
}
