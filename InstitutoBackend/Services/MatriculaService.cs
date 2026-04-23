using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IMatriculaService
    {
        List<Matricula> ObtenerTodos();
        Matricula ObtenerPorId(Guid id);
        Matricula Crear(Matricula matricula);
        Matricula Actualizar(Guid id, Matricula matriculaActualizada);
        bool Eliminar(Guid id);
    }

    public class MatriculaService : IMatriculaService
    {
        private readonly colegioDbContext _context;

        public MatriculaService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Matricula> ObtenerTodos()
        {
            return _context.Matricula.ToList();
        }

        public Matricula ObtenerPorId(Guid id)
        {
            return _context.Matricula.Find(id);
        }

        public Matricula Crear(Matricula matricula)
        {
            if (matricula.MatId == Guid.Empty) matricula.MatId = Guid.NewGuid();

            _context.Matricula.Add(matricula);
            _context.SaveChanges();
            return matricula;
        }

        public Matricula Actualizar(Guid id, Matricula matriculaActualizada)
        {
            var entidad = _context.Matricula.Find(id);
            if (entidad == null) return null;

            entidad.MatAluId = matriculaActualizada.MatAluId;
            entidad.MatGruId = matriculaActualizada.MatGruId;
            entidad.MatFechaInscripcion = matriculaActualizada.MatFechaInscripcion;
            entidad.MatEsRepetidor = matriculaActualizada.MatEsRepetidor;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var matricula = _context.Matricula.Find(id);
            if (matricula == null) return false;

            _context.Matricula.Remove(matricula);
            _context.SaveChanges();
            return true;
        }
    }
}
