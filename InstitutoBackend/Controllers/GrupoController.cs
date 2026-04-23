using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrupoController : ControllerBase
    {
        private readonly IGrupoService _grupoService;

        public GrupoController(IGrupoService grupoService)
        {
            _grupoService = grupoService;
        }

        // ===================== //
        // GET: api/Grupo        //
        // ===================== //
        [HttpGet]
        public ActionResult<List<Grupo>> GetGrupos()
        {
            var grupos = _grupoService.ObtenerTodos();
            return Ok(grupos);
        }

        // ===================== //
        // GET: api/Grupo/{id}   //
        // ===================== //
        [HttpGet("{id}")]
        public ActionResult<Grupo> GetGrupo(Guid id)
        {
            var grupo = _grupoService.ObtenerPorId(id);
            if (grupo == null) return NotFound();

            return Ok(grupo);
        }

        // ===================== //
        // POST: api/Grupo       //
        // ===================== //
        [HttpPost]
        public ActionResult<Grupo> CreateGrupo([FromBody] Grupo grupo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var nuevo = _grupoService.Crear(grupo);
            return CreatedAtAction(nameof(GetGrupo), new { id = nuevo.GruId }, nuevo);
        }

        // ======================== //
        // PUT: api/Grupo/{id}      //
        // ======================== //
        [HttpPut("{id}")]
        public ActionResult<Grupo> PutGrupo(Guid id, [FromBody] Grupo grupoActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var actualizado = _grupoService.Actualizar(id, grupoActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El grupo no existe." });

            return Ok(actualizado);
        }

        // ========================== //
        // DELETE: api/Grupo/{id}     //
        // ========================== //
        [HttpDelete("{id}")]
        public IActionResult DeleteGrupo(Guid id)
        {
            var eliminado = _grupoService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
