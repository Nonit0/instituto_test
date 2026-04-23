using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PadreTutorController : ControllerBase
    {
        private readonly IPadreTutorService _padreTutorService;

        public PadreTutorController(IPadreTutorService padreTutorService)
        {
            _padreTutorService = padreTutorService;
        }

        // ========================= //
        // GET: api/PadreTutor       //
        // ========================= //
        [HttpGet]
        public ActionResult<List<PadreTutor>> GetPadresTutores()
        {
            var padres = _padreTutorService.ObtenerTodos();
            return Ok(padres);
        }

        // ========================= //
        // GET: api/PadreTutor/{id}  //
        // ========================= //
        [HttpGet("{id}")]
        public ActionResult<PadreTutor> GetPadreTutor(Guid id)
        {
            var padreTutor = _padreTutorService.ObtenerPorId(id);
            if (padreTutor == null) return NotFound();

            return Ok(padreTutor);
        }

        // ========================= //
        // POST: api/PadreTutor      //
        // ========================= //
        [HttpPost]
        public ActionResult<PadreTutor> CreatePadreTutor([FromBody] PadreTutor padreTutor)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_padreTutorService.ExisteDni(padreTutor.PadDni))
            {
                return BadRequest(new { mensaje = "Ya existe un padre/tutor con ese DNI." });
            }

            var nuevo = _padreTutorService.Crear(padreTutor);
            return CreatedAtAction(nameof(GetPadreTutor), new { id = nuevo.PadId }, nuevo);
        }

        // ============================ //
        // PUT: api/PadreTutor/{id}      //
        // ============================ //
        [HttpPut("{id}")]
        public ActionResult<PadreTutor> PutPadreTutor(Guid id, [FromBody] PadreTutor padreTutorActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_padreTutorService.ExisteDni(padreTutorActualizado.PadDni, id))
            {
                return BadRequest(new { mensaje = "Ya existe un padre/tutor con ese DNI." });
            }

            var actualizado = _padreTutorService.Actualizar(id, padreTutorActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El padre/tutor no existe." });

            return Ok(actualizado);
        }

        // ============================== //
        // DELETE: api/PadreTutor/{id}    //
        // ============================== //
        [HttpDelete("{id}")]
        public IActionResult DeletePadreTutor(Guid id)
        {
            var eliminado = _padreTutorService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
