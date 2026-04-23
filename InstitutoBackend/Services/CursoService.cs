using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface ICursoService
    {
        List<Curso> ObtenerTodos();
        Curso ObtenerPorId(Guid id);
        Curso Crear(Curso curso);
        Curso Actualizar(Guid id, Curso cursoActualizado);
        bool Eliminar(Guid id);
        bool ExisteNivel(string nivel, Guid? idExcluir = null);
    }

    public class CursoService : ICursoService
    {
        private readonly colegioDbContext _context;

        public CursoService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Curso> ObtenerTodos()
        {
            return _context.Curso.ToList();
        }

        public Curso ObtenerPorId(Guid id)
        {
            return _context.Curso.Find(id);
        }

        public Curso Crear(Curso curso)
        {
            if (curso.CurId == Guid.Empty) curso.CurId = Guid.NewGuid();

            _context.Curso.Add(curso);
            _context.SaveChanges();
            return curso;
        }

        public Curso Actualizar(Guid id, Curso cursoActualizado)
        {
            var entidad = _context.Curso.Find(id);
            if (entidad == null) return null;

            entidad.CurNivel = cursoActualizado.CurNivel;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var curso = _context.Curso.Find(id);
            if (curso == null) return false;

            _context.Curso.Remove(curso);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteNivel(string nivel, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.Curso.Any(c => c.CurNivel == nivel && c.CurId != idExcluir.Value);
            }
            return _context.Curso.Any(c => c.CurNivel == nivel);
        }
    }
}
