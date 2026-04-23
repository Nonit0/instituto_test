using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculaController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculaController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }

        // ======================= //
        // GET: api/Matricula      //
        // ======================= //
        [HttpGet]
        public ActionResult<List<Matricula>> GetMatriculas()
        {
            var matriculas = _matriculaService.ObtenerTodos();
            return Ok(matriculas);
        }

        // ======================= //
        // GET: api/Matricula/{id} //
        // ======================= //
        [HttpGet("{id}")]
        public ActionResult<Matricula> GetMatricula(Guid id)
        {
            var matricula = _matriculaService.ObtenerPorId(id);
            if (matricula == null) return NotFound();

            return Ok(matricula);
        }

        // ======================= //
        // POST: api/Matricula     //
        // ======================= //
        [HttpPost]
        public ActionResult<Matricula> CreateMatricula([FromBody] Matricula matricula)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var nueva = _matriculaService.Crear(matricula);
            return CreatedAtAction(nameof(GetMatricula), new { id = nueva.MatId }, nueva);
        }

        // ========================== //
        // PUT: api/Matricula/{id}     //
        // ========================== //
        [HttpPut("{id}")]
        public ActionResult<Matricula> PutMatricula(Guid id, [FromBody] Matricula matriculaActualizada)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var actualizada = _matriculaService.Actualizar(id, matriculaActualizada);
            if (actualizada == null) return NotFound(new { mensaje = "La matrícula no existe." });

            return Ok(actualizada);
        }

        // ============================ //
        // DELETE: api/Matricula/{id}   //
        // ============================ //
        [HttpDelete("{id}")]
        public IActionResult DeleteMatricula(Guid id)
        {
            var eliminada = _matriculaService.Eliminar(id);
            if (!eliminada) return NotFound();

            return NoContent();
        }
    }
}
