using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IGrupoService
    {
        List<Grupo> ObtenerTodos();
        Grupo ObtenerPorId(Guid id);
        Grupo Crear(Grupo grupo);
        Grupo Actualizar(Guid id, Grupo grupoActualizado);
        bool Eliminar(Guid id);
    }

    public class GrupoService : IGrupoService
    {
        private readonly colegioDbContext _context;

        public GrupoService(colegioDbContext context)
        {
            _context = context;
        }

        public List<Grupo> ObtenerTodos()
        {
            return _context.Grupo.ToList();
        }

        public Grupo ObtenerPorId(Guid id)
        {
            return _context.Grupo.Find(id);
        }

        public Grupo Crear(Grupo grupo)
        {
            if (grupo.GruId == Guid.Empty) grupo.GruId = Guid.NewGuid();

            _context.Grupo.Add(grupo);
            _context.SaveChanges();
            return grupo;
        }

        public Grupo Actualizar(Guid id, Grupo grupoActualizado)
        {
            var entidad = _context.Grupo.Find(id);
            if (entidad == null) return null;

            entidad.GruCurId = grupoActualizado.GruCurId;
            entidad.GruAnioAcdId = grupoActualizado.GruAnioAcdId;
            entidad.GruIdentificador = grupoActualizado.GruIdentificador;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var grupo = _context.Grupo.Find(id);
            if (grupo == null) return false;

            _context.Grupo.Remove(grupo);
            _context.SaveChanges();
            return true;
        }
    }
}
