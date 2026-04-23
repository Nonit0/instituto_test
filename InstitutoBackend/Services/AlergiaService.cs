using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IAlergiaService
    {
        List<Alergia> ObtenerTodos();
        Alergia ObtenerPorId(Guid id);
        Alergia Crear(Alergia alergia);
        Alergia Actualizar(Guid id, Alergia alergiaActualizada);
        bool Eliminar(Guid id);
        bool ExisteNombre(string nombre, Guid? idExcluir = null);
    }

    public class AlergiaService : IAlergiaService
    {
        private readonly colegioDbContext _context;

        public AlergiaService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Alergia> ObtenerTodos()
        {
            return _context.Alergia.ToList();
        }

        public Alergia ObtenerPorId(Guid id)
        {
            return _context.Alergia.Find(id);
        }

        public Alergia Crear(Alergia alergia)
        {
            if (alergia.AlerId == Guid.Empty) alergia.AlerId = Guid.NewGuid();

            _context.Alergia.Add(alergia);
            _context.SaveChanges();
            return alergia;
        }

        public Alergia Actualizar(Guid id, Alergia alergiaActualizada)
        {
            var entidad = _context.Alergia.Find(id);
            if (entidad == null) return null;

            entidad.AlerNombre = alergiaActualizada.AlerNombre;
            entidad.AlerGravedad = alergiaActualizada.AlerGravedad;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var alergia = _context.Alergia.Find(id);
            if (alergia == null) return false;

            _context.Alergia.Remove(alergia);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteNombre(string nombre, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.Alergia.Any(a => a.AlerNombre == nombre && a.AlerId != idExcluir.Value);
            }
            return _context.Alergia.Any(a => a.AlerNombre == nombre);
        }
    }
}