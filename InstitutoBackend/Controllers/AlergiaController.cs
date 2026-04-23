using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlergiaController : ControllerBase
    {
        private readonly IAlergiaService _alergiaService;

        public AlergiaController(IAlergiaService alergiaService)
        {
            _alergiaService = alergiaService;
        }

        // ===================== //
        // GET: api/Alergia      //
        // ===================== //
        [HttpGet]
        public ActionResult<List<Alergia>> GetAlergias()
        {
            var alergias = _alergiaService.ObtenerTodos();
            return Ok(alergias);
        }

        // ===================== //
        // GET: api/Alergia/{id} //
        // ===================== //
        [HttpGet("{id}")]
        public ActionResult<Alergia> GetAlergia(Guid id)
        {
            var alergia = _alergiaService.ObtenerPorId(id);
            if (alergia == null) return NotFound();

            return Ok(alergia);
        }

        // ===================== //
        // POST: api/Alergia     //
        // ===================== //
        [HttpPost]
        public ActionResult<Alergia> CreateAlergia([FromBody] Alergia alergia)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_alergiaService.ExisteNombre(alergia.AlerNombre))
            {
                return BadRequest(new { mensaje = "Ya existe una alergia con ese nombre." });
            }

            var nueva = _alergiaService.Crear(alergia);
            return CreatedAtAction(nameof(GetAlergia), new { id = nueva.AlerId }, nueva);
        }

        // ======================== //
        // PUT: api/Alergia/{id}    //
        // ======================== //
        [HttpPut("{id}")]
        public ActionResult<Alergia> PutAlergia(Guid id, [FromBody] Alergia alergiaActualizada)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_alergiaService.ExisteNombre(alergiaActualizada.AlerNombre, id))
            {
                return BadRequest(new { mensaje = "Ya existe una alergia con ese nombre." });
            }

            var actualizada = _alergiaService.Actualizar(id, alergiaActualizada);
            if (actualizada == null) return NotFound(new { mensaje = "La alergia no existe." });

            return Ok(actualizada);
        }

        // ========================== //
        // DELETE: api/Alergia/{id}   //
        // ========================== //
        [HttpDelete("{id}")]
        public IActionResult DeleteAlergia(Guid id)
        {
            var eliminada = _alergiaService.Eliminar(id);
            if (!eliminada) return NotFound();

            return NoContent();
        }
    }
}