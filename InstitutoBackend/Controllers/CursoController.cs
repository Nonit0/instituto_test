using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _cursoService;

        public CursoController(ICursoService cursoService)
        {
            _cursoService = cursoService;
        }

        // ===================== //
        // GET: api/Curso        //
        // ===================== //
        [HttpGet]
        public ActionResult<List<Curso>> GetCursos()
        {
            var cursos = _cursoService.ObtenerTodos();
            return Ok(cursos);
        }

        // ===================== //
        // GET: api/Curso/{id}   //
        // ===================== //
        [HttpGet("{id}")]
        public ActionResult<Curso> GetCurso(Guid id)
        {
            var curso = _cursoService.ObtenerPorId(id);
            if (curso == null) return NotFound();

            return Ok(curso);
        }

        // ===================== //
        // POST: api/Curso       //
        // ===================== //
        [HttpPost]
        public ActionResult<Curso> CreateCurso([FromBody] Curso curso)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_cursoService.ExisteNivel(curso.CurNivel))
            {
                return BadRequest(new { mensaje = "Ya existe un curso con ese nivel." });
            }

            var nuevo = _cursoService.Crear(curso);
            return CreatedAtAction(nameof(GetCurso), new { id = nuevo.CurId }, nuevo);
        }

        // ======================== //
        // PUT: api/Curso/{id}      //
        // ======================== //
        [HttpPut("{id}")]
        public ActionResult<Curso> PutCurso(Guid id, [FromBody] Curso cursoActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_cursoService.ExisteNivel(cursoActualizado.CurNivel, id))
            {
                return BadRequest(new { mensaje = "Ya existe un curso con ese nivel." });
            }

            var actualizado = _cursoService.Actualizar(id, cursoActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El curso no existe." });

            return Ok(actualizado);
        }

        // ========================== //
        // DELETE: api/Curso/{id}     //
        // ========================== //
        [HttpDelete("{id}")]
        public IActionResult DeleteCurso(Guid id)
        {
            var eliminado = _cursoService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
