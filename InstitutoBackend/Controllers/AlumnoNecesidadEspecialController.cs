using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlumnoNecesidadEspecialController : ControllerBase
    {
        private readonly IAlumnoNecesidadEspecialService _alumnoNecesidadService;

        public AlumnoNecesidadEspecialController(IAlumnoNecesidadEspecialService alumnoNecesidadService)
        {
            _alumnoNecesidadService = alumnoNecesidadService;
        }

        // ====================================== //
        // GET: api/AlumnoNecesidadEspecial        //
        // ====================================== //
        [HttpGet]
        public ActionResult<List<AlumnoNecesidadEspecial>> GetAlumnoNecesidades()
        {
            var alumnoNecesidades = _alumnoNecesidadService.ObtenerTodos();
            return Ok(alumnoNecesidades);
        }

        // ====================================================== //
        // GET: api/AlumnoNecesidadEspecial/{alumnoId}/{necesidadId} //
        // ====================================================== //
        [HttpGet("{alumnoId}/{necesidadId}")]
        public ActionResult<AlumnoNecesidadEspecial> GetAlumnoNecesidad(Guid alumnoId, Guid necesidadId)
        {
            var alumnoNecesidad = _alumnoNecesidadService.ObtenerPorId(alumnoId, necesidadId);
            if (alumnoNecesidad == null) return NotFound();

            return Ok(alumnoNecesidad);
        }

        // ====================================== //
        // POST: api/AlumnoNecesidadEspecial       //
        // ====================================== //
        [HttpPost]
        public ActionResult<AlumnoNecesidadEspecial> CreateAlumnoNecesidad([FromBody] AlumnoNecesidadEspecial alumnoNecesidad)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_alumnoNecesidadService.Existe(alumnoNecesidad.AluNeeAlumnoId, alumnoNecesidad.AluNeeNeeId))
            {
                return BadRequest(new { mensaje = "Esta relación alumno-necesidad especial ya existe." });
            }

            var nueva = _alumnoNecesidadService.Crear(alumnoNecesidad);
            return CreatedAtAction(nameof(GetAlumnoNecesidad), new { alumnoId = nueva.AluNeeAlumnoId, necesidadId = nueva.AluNeeNeeId }, nueva);
        }

        // ========================================================== //
        // PUT: api/AlumnoNecesidadEspecial/{alumnoId}/{necesidadId}    //
        // ========================================================== //
        [HttpPut("{alumnoId}/{necesidadId}")]
        public ActionResult<AlumnoNecesidadEspecial> PutAlumnoNecesidad(Guid alumnoId, Guid necesidadId, [FromBody] AlumnoNecesidadEspecial alumnoNecesidadActualizada)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var actualizada = _alumnoNecesidadService.Actualizar(alumnoId, necesidadId, alumnoNecesidadActualizada);
            if (actualizada == null) return NotFound(new { mensaje = "La relación alumno-necesidad especial no existe." });

            return Ok(actualizada);
        }

        // ============================================================ //
        // DELETE: api/AlumnoNecesidadEspecial/{alumnoId}/{necesidadId}  //
        // ============================================================ //
        [HttpDelete("{alumnoId}/{necesidadId}")]
        public IActionResult DeleteAlumnoNecesidad(Guid alumnoId, Guid necesidadId)
        {
            var eliminada = _alumnoNecesidadService.Eliminar(alumnoId, necesidadId);
            if (!eliminada) return NotFound();

            return NoContent();
        }
    }
}
