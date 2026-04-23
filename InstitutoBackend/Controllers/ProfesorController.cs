using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfesorController : ControllerBase
    {
        private readonly IProfesorService _profesorService;

        public ProfesorController(IProfesorService profesorService)
        {
            _profesorService = profesorService;
        }

        // ======================= //
        // GET: api/Profesor       //
        // ======================= //
        [HttpGet]
        public ActionResult<List<Profesor>> GetProfesores()
        {
            var profesores = _profesorService.ObtenerTodos();
            return Ok(profesores);
        }

        // ======================= //
        // GET: api/Profesor/{id}  //
        // ======================= //
        [HttpGet("{id}")]
        public ActionResult<Profesor> GetProfesor(Guid id)
        {
            var profesor = _profesorService.ObtenerPorId(id);
            if (profesor == null) return NotFound();

            return Ok(profesor);
        }

        // ======================= //
        // POST: api/Profesor      //
        // ======================= //
        [HttpPost]
        public ActionResult<Profesor> CreateProfesor([FromBody] Profesor profesor)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_profesorService.ExisteDni(profesor.ProfDni))
            {
                return BadRequest(new { mensaje = "Ya existe un profesor con ese DNI." });
            }

            var nuevo = _profesorService.Crear(profesor);
            return CreatedAtAction(nameof(GetProfesor), new { id = nuevo.ProfId }, nuevo);
        }

        // ========================== //
        // PUT: api/Profesor/{id}      //
        // ========================== //
        [HttpPut("{id}")]
        public ActionResult<Profesor> PutProfesor(Guid id, [FromBody] Profesor profesorActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_profesorService.ExisteDni(profesorActualizado.ProfDni, id))
            {
                return BadRequest(new { mensaje = "Ya existe un profesor con ese DNI." });
            }

            var actualizado = _profesorService.Actualizar(id, profesorActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El profesor no existe." });

            return Ok(actualizado);
        }

        // ============================ //
        // DELETE: api/Profesor/{id}    //
        // ============================ //
        [HttpDelete("{id}")]
        public IActionResult DeleteProfesor(Guid id)
        {
            var eliminado = _profesorService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
