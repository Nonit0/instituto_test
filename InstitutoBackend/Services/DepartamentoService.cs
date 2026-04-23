using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IDepartamentoService
    {
        List<Departamento> ObtenerTodos();
        Departamento ObtenerPorId(Guid id);
        Departamento Crear(Departamento departamento);
        Departamento Actualizar(Guid id, Departamento departamentoActualizado);
        bool Eliminar(Guid id);
        bool ExisteNombre(string nombre, Guid? idExcluir = null);
    }

    public class DepartamentoService : IDepartamentoService
    {
        private readonly colegioDbContext _context;

        public DepartamentoService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Departamento> ObtenerTodos()
        {
            return _context.Departamento.ToList();
        }

        public Departamento ObtenerPorId(Guid id)
        {
            return _context.Departamento.Find(id);
        }

        public Departamento Crear(Departamento departamento)
        {
            if (departamento.DepId == Guid.Empty) departamento.DepId = Guid.NewGuid();

            _context.Departamento.Add(departamento);
            _context.SaveChanges();
            return departamento;
        }

        public Departamento Actualizar(Guid id, Departamento departamentoActualizado)
        {
            var entidad = _context.Departamento.Find(id);
            if (entidad == null) return null;

            entidad.DepNombre = departamentoActualizado.DepNombre;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var departamento = _context.Departamento.Find(id);
            if (departamento == null) return false;

            _context.Departamento.Remove(departamento);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteNombre(string nombre, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.Departamento.Any(d => d.DepNombre == nombre && d.DepId != idExcluir.Value);
            }
            return _context.Departamento.Any(d => d.DepNombre == nombre);
        }
    }
}
