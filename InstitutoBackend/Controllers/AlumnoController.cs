using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlumnoController : ControllerBase
    {
        private readonly IAlumnoService _alumnoService;

        public AlumnoController(IAlumnoService alumnoService)
        {
            _alumnoService = alumnoService;
        }

        // ===================== //
        // GET: api/Alumno       //
        // ===================== //
        [HttpGet]
        public ActionResult<List<Alumno>> GetAlumnos()
        {
            var alumnos = _alumnoService.ObtenerTodos();
            return Ok(alumnos);
        }

        // ===================== //
        // GET: api/Alumno/{id}  //
        // ===================== //
        [HttpGet("{id}")]
        public ActionResult<Alumno> GetAlumno(Guid id)
        {
            var alumno = _alumnoService.ObtenerPorId(id);
            if (alumno == null) return NotFound();

            return Ok(alumno);
        }

        // ===================== //
        // POST: api/Alumno      //
        // ===================== //
        [HttpPost]
        public ActionResult<Alumno> CreateAlumno([FromBody] Alumno alumno)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!string.IsNullOrEmpty(alumno.AluDni) && _alumnoService.ExisteDni(alumno.AluDni))
            {
                return BadRequest(new { mensaje = "Ya existe un alumno con ese DNI." });
            }

            var nuevo = _alumnoService.Crear(alumno);
            return CreatedAtAction(nameof(GetAlumno), new { id = nuevo.AluId }, nuevo);
        }

        // ======================== //
        // PUT: api/Alumno/{id}     //
        // ======================== //
        [HttpPut("{id}")]
        public ActionResult<Alumno> PutAlumno(Guid id, [FromBody] Alumno alumnoActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (!string.IsNullOrEmpty(alumnoActualizado.AluDni) && _alumnoService.ExisteDni(alumnoActualizado.AluDni, id))
            {
                return BadRequest(new { mensaje = "Ya existe un alumno con ese DNI." });
            }

            var actualizado = _alumnoService.Actualizar(id, alumnoActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El alumno no existe." });

            return Ok(actualizado);
        }

        // ========================== //
        // DELETE: api/Alumno/{id}    //
        // ========================== //
        [HttpDelete("{id}")]
        public IActionResult DeleteAlumno(Guid id)
        {
            var eliminado = _alumnoService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }

        // =============================================== //
        // POST: api/Alumno/{id}/padres/{padreId}          //
        // =============================================== //
        [HttpPost("{id}/padres/{padreId}")]
        public IActionResult AsignarPadre(Guid id, Guid padreId)
        {
            var exito = _alumnoService.AsignarPadre(id, padreId);
            if (!exito) return BadRequest(new { mensaje = "No se pudo asignar el padre. Verifica que ambos IDs existan." });

            return Ok(new { mensaje = "Padre asignado correctamente." });
        }

        // =============================================== //
        // DELETE: api/Alumno/{id}/padres/{padreId}        //
        // =============================================== //
        [HttpDelete("{id}/padres/{padreId}")]
        public IActionResult RemoverPadre(Guid id, Guid padreId)
        {
            var exito = _alumnoService.RemoverPadre(id, padreId);
            if (!exito) return NotFound(new { mensaje = "La relación entre el alumno y el padre no existe." });

            return Ok(new { mensaje = "Padre removido correctamente." });
        }
    }
}
