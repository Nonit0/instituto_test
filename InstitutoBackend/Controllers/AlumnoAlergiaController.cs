using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlumnoAlergiaController : ControllerBase
    {
        private readonly IAlumnoAlergiaService _alumnoAlergiaService;

        public AlumnoAlergiaController(IAlumnoAlergiaService alumnoAlergiaService)
        {
            _alumnoAlergiaService = alumnoAlergiaService;
        }

        // ========================== //
        // GET: api/AlumnoAlergia     //
        // ========================== //
        [HttpGet]
        public ActionResult<List<AlumnoAlergia>> GetAlumnoAlergias()
        {
            var alumnoAlergias = _alumnoAlergiaService.ObtenerTodos();
            return Ok(alumnoAlergias);
        }

        // ========================================== //
        // GET: api/AlumnoAlergia/{alumnoId}/{alerId} //
        // ========================================== //
        [HttpGet("{alumnoId}/{alerId}")]
        public ActionResult<AlumnoAlergia> GetAlumnoAlergia(Guid alumnoId, Guid alerId)
        {
            var alumnoAlergia = _alumnoAlergiaService.ObtenerPorId(alumnoId, alerId);
            if (alumnoAlergia == null) return NotFound();

            return Ok(alumnoAlergia);
        }

        // ========================== //
        // POST: api/AlumnoAlergia    //
        // ========================== //
        /*
        [HttpPost]
        public ActionResult<AlumnoAlergia> CreateAlumnoAlergia([FromBody] AlumnoAlergia alumnoAlergia)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_alumnoAlergiaService.Existe(alumnoAlergia.AluAlerAlumnoId, alumnoAlergia.AluAlerAlerId))
            {
                return BadRequest(new { mensaje = "Esta relación alumno-alergia ya existe." });
            }

            var nueva = _alumnoAlergiaService.Crear(alumnoAlergia);
            return CreatedAtAction(nameof(GetAlumnoAlergia), new { alumnoId = nueva.AluAlerAlumnoId, alerId = nueva.AluAlerAlerId }, nueva);
        }
        */
        
        // ============================================ //
        // PUT: api/AlumnoAlergia/{alumnoId}/{alerId}   //
        // ============================================ //
        [HttpPut("{alumnoId}/{alerId}")]
        public ActionResult<AlumnoAlergia> PutAlumnoAlergia(Guid alumnoId, Guid alerId, [FromBody] AlumnoAlergia alumnoAlergiaActualizada)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var actualizada = _alumnoAlergiaService.Actualizar(alumnoId, alerId, alumnoAlergiaActualizada);
            if (actualizada == null) return NotFound(new { mensaje = "La relación alumno-alergia no existe." });

            return Ok(actualizada);
        }

        // ============================================== //
        // DELETE: api/AlumnoAlergia/{alumnoId}/{alerId}  //
        // ============================================== //
        [HttpDelete("{alumnoId}/{alerId}")]
        public IActionResult DeleteAlumnoAlergia(Guid alumnoId, Guid alerId)
        {
            var eliminada = _alumnoAlergiaService.Eliminar(alumnoId, alerId);
            if (!eliminada) return NotFound();

            return NoContent();
        }
    }
}
