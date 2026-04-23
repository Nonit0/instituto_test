using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InstitutoBackend.Models;

namespace InstitutoBackend.Services
{
    public interface IPadreTutorService
    {
        List<PadreTutor> ObtenerTodos();
        PadreTutor ObtenerPorId(Guid id);
        PadreTutor Crear(PadreTutor padreTutor);
        PadreTutor Actualizar(Guid id, PadreTutor padreTutorActualizado);
        bool Eliminar(Guid id);
        bool ExisteDni(string dni, Guid? idExcluir = null);
    }

    public class PadreTutorService : IPadreTutorService
    {
        private readonly colegioDbContext _context;

        public PadreTutorService(colegioDbContext context)
        {
            _context = context;
        }

        public List<PadreTutor> ObtenerTodos()
        {
            return _context.PadreTutor.ToList();
        }

        public PadreTutor ObtenerPorId(Guid id)
        {
            return _context.PadreTutor.Find(id);
        }

        public PadreTutor Crear(PadreTutor padreTutor)
        {
            if (padreTutor.PadId == Guid.Empty) padreTutor.PadId = Guid.NewGuid();

            _context.PadreTutor.Add(padreTutor);
            _context.SaveChanges();
            return padreTutor;
        }

        public PadreTutor Actualizar(Guid id, PadreTutor padreTutorActualizado)
        {
            var entidad = _context.PadreTutor.Find(id);
            if (entidad == null) return null;

            entidad.PadDni = padreTutorActualizado.PadDni;
            entidad.PadNombre = padreTutorActualizado.PadNombre;
            entidad.PadApellidos = padreTutorActualizado.PadApellidos;
            entidad.PadTelefono = padreTutorActualizado.PadTelefono;
            entidad.PadEmail = padreTutorActualizado.PadEmail;

            _context.SaveChanges();
            return entidad;
        }

        public bool Eliminar(Guid id)
        {
            var padreTutor = _context.PadreTutor.Find(id);
            if (padreTutor == null) return false;

            _context.PadreTutor.Remove(padreTutor);
            _context.SaveChanges();
            return true;
        }

        public bool ExisteDni(string dni, Guid? idExcluir = null)
        {
            if (idExcluir.HasValue)
            {
                return _context.PadreTutor.Any(p => p.PadDni == dni && p.PadId != idExcluir.Value);
            }
            return _context.PadreTutor.Any(p => p.PadDni == dni);
        }
    }
}
