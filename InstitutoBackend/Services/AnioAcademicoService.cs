using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IAnioAcademicoService
    {
        List<AnioAcademico> ObtenerTodos();
        AnioAcademico ObtenerPorId(Guid id);
        AnioAcademico Crear(AnioAcademico anioAcademico);
        AnioAcademico Actualizar(Guid id, AnioAcademico anioAcademicoActualizado);
        bool Eliminar(Guid id);
        bool ExisteNombre(string nombre, Guid? idExcluir = null);
    }

    public class AnioAcademicoService : IAnioAcademicoService
    {
        private readonly colegioDbContext _context;

        public AnioAcademicoService(colegioDbContext context)
        {
            _context = context;
        }

        public List<AnioAcademico> ObtenerTodos()
        {
            return _context.AnioAcademico.ToList();
        }

        public AnioAcademico ObtenerPorId(Guid id)
        {
            return _context.AnioAcademico.Find(id);
        }

        public AnioAcademico Crear(AnioAcademico anioAcademico)
        {
            if (anioAcademico.AnioAcdId == Guid.Empty) anioAcademico.AnioAcdId = Guid.NewGuid();

            _context.AnioAcademico.Add(anioAcademico);
            _context.SaveChanges();
            return anioAcademico;
        }

        public AnioAcademico Actualizar(Guid id, AnioAcademico anioAcademicoActualizado)
        {
            var entidad = _context.AnioAcademico.Find(id);
            if (entidad == null) return null;

            entidad.AnioAcdNombre = anioAcademicoActualizado.AnioAcdNombre;
            entidad.AnioAcdFechaInicio = anioAcademicoActualizado.AnioAcdFechaInicio;
            entidad.AnioAcdFechaFin = anioAcademicoActualizado.AnioAcdFechaFin;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var anioAcademico = _context.AnioAcademico.Find(id);
            if (anioAcademico == null) return false;

            _context.AnioAcademico.Remove(anioAcademico);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteNombre(string nombre, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.AnioAcademico.Any(a => a.AnioAcdNombre == nombre && a.AnioAcdId != idExcluir.Value);
            }
            return _context.AnioAcademico.Any(a => a.AnioAcdNombre == nombre);
        }
    }
}
