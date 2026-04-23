using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface INecesidadEspecialService
    {
        List<NecesidadEspecial> ObtenerTodos();
        NecesidadEspecial ObtenerPorId(Guid id);
        NecesidadEspecial Crear(NecesidadEspecial necesidadEspecial);
        NecesidadEspecial Actualizar(Guid id, NecesidadEspecial necesidadEspecialActualizada);
        bool Eliminar(Guid id);
        bool ExisteTipo(string tipo, Guid? idExcluir = null);
    }

    public class NecesidadEspecialService : INecesidadEspecialService
    {
        private readonly colegioDbContext _context;

        public NecesidadEspecialService(colegioDbContext context)
        {
            _context = context;
        }

        public List<NecesidadEspecial> ObtenerTodos()
        {
            return _context.NecesidadEspecial.ToList();
        }

        public NecesidadEspecial ObtenerPorId(Guid id)
        {
            return _context.NecesidadEspecial.Find(id);
        }

        public NecesidadEspecial Crear(NecesidadEspecial necesidadEspecial)
        {
            if (necesidadEspecial.NeeId == Guid.Empty) necesidadEspecial.NeeId = Guid.NewGuid();

            _context.NecesidadEspecial.Add(necesidadEspecial);
            _context.SaveChanges();
            return necesidadEspecial;
        }

        public NecesidadEspecial Actualizar(Guid id, NecesidadEspecial necesidadEspecialActualizada)
        {
            var entidad = _context.NecesidadEspecial.Find(id);
            if (entidad == null) return null;

            entidad.NeeTipo = necesidadEspecialActualizada.NeeTipo;
            entidad.NeeRequiereAdaptacion = necesidadEspecialActualizada.NeeRequiereAdaptacion;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var necesidadEspecial = _context.NecesidadEspecial.Find(id);
            if (necesidadEspecial == null) return false;

            _context.NecesidadEspecial.Remove(necesidadEspecial);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteTipo(string tipo, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.NecesidadEspecial.Any(n => n.NeeTipo == tipo && n.NeeId != idExcluir.Value);
            }
            return _context.NecesidadEspecial.Any(n => n.NeeTipo == tipo);
        }
    }
}
