using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnioAcademicoController : ControllerBase
    {
        private readonly IAnioAcademicoService _anioAcademicoService;

        public AnioAcademicoController(IAnioAcademicoService anioAcademicoService)
        {
            _anioAcademicoService = anioAcademicoService;
        }

        // =========================== //
        // GET: api/AnioAcademico      //
        // =========================== //
        [HttpGet]
        public ActionResult<List<AnioAcademico>> GetAniosAcademicos()
        {
            var anios = _anioAcademicoService.ObtenerTodos();
            return Ok(anios);
        }

        // =========================== //
        // GET: api/AnioAcademico/{id} //
        // =========================== //
        [HttpGet("{id}")]
        public ActionResult<AnioAcademico> GetAnioAcademico(Guid id)
        {
            var anioAcademico = _anioAcademicoService.ObtenerPorId(id);
            if (anioAcademico == null) return NotFound();

            return Ok(anioAcademico);
        }

        // =========================== //
        // POST: api/AnioAcademico     //
        // =========================== //
        [HttpPost]
        public ActionResult<AnioAcademico> CreateAnioAcademico([FromBody] AnioAcademico anioAcademico)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_anioAcademicoService.ExisteNombre(anioAcademico.AnioAcdNombre))
            {
                return BadRequest(new { mensaje = "Ya existe un año académico con ese nombre." });
            }

            var nuevo = _anioAcademicoService.Crear(anioAcademico);
            return CreatedAtAction(nameof(GetAnioAcademico), new { id = nuevo.AnioAcdId }, nuevo);
        }

        // ============================== //
        // PUT: api/AnioAcademico/{id}     //
        // ============================== //
        [HttpPut("{id}")]
        public ActionResult<AnioAcademico> PutAnioAcademico(Guid id, [FromBody] AnioAcademico anioAcademicoActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_anioAcademicoService.ExisteNombre(anioAcademicoActualizado.AnioAcdNombre, id))
            {
                return BadRequest(new { mensaje = "Ya existe un año académico con ese nombre." });
            }

            var actualizado = _anioAcademicoService.Actualizar(id, anioAcademicoActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El año académico no existe." });

            return Ok(actualizado);
        }

        // ================================ //
        // DELETE: api/AnioAcademico/{id}   //
        // ================================ //
        [HttpDelete("{id}")]
        public IActionResult DeleteAnioAcademico(Guid id)
        {
            var eliminado = _anioAcademicoService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
