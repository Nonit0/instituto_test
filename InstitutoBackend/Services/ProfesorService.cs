using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IProfesorService
    {
        List<Profesor> ObtenerTodos();
        Profesor ObtenerPorId(Guid id);
        Profesor Crear(Profesor profesor);
        Profesor Actualizar(Guid id, Profesor profesorActualizado);
        bool Eliminar(Guid id);
        bool ExisteDni(string dni, Guid? idExcluir = null);
    }

    public class ProfesorService : IProfesorService
    {
        private readonly colegioDbContext _context;

        public ProfesorService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Profesor> ObtenerTodos()
        {
            return _context.Profesor.ToList();
        }

        public Profesor ObtenerPorId(Guid id)
        {
            return _context.Profesor.Find(id);
        }

        public Profesor Crear(Profesor profesor)
        {
            if (profesor.ProfId == Guid.Empty) profesor.ProfId = Guid.NewGuid();

            _context.Profesor.Add(profesor);
            _context.SaveChanges();
            return profesor;
        }

        public Profesor Actualizar(Guid id, Profesor profesorActualizado)
        {
            var entidad = _context.Profesor.Find(id);
            if (entidad == null) return null;

            entidad.ProfDepId = profesorActualizado.ProfDepId;
            entidad.ProfDni = profesorActualizado.ProfDni;
            entidad.ProfNombre = profesorActualizado.ProfNombre;
            entidad.ProfApellidos = profesorActualizado.ProfApellidos;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var profesor = _context.Profesor.Find(id);
            if (profesor == null) return false;

            _context.Profesor.Remove(profesor);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteDni(string dni, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.Profesor.Any(p => p.ProfDni == dni && p.ProfId != idExcluir.Value);
            }
            return _context.Profesor.Any(p => p.ProfDni == dni);
        }
    }
}
