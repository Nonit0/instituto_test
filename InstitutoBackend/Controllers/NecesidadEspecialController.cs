using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NecesidadEspecialController : ControllerBase
    {
        private readonly INecesidadEspecialService _necesidadEspecialService;

        public NecesidadEspecialController(INecesidadEspecialService necesidadEspecialService)
        {
            _necesidadEspecialService = necesidadEspecialService;
        }

        // ================================ //
        // GET: api/NecesidadEspecial       //
        // ================================ //
        [HttpGet]
        public ActionResult<List<NecesidadEspecial>> GetNecesidadesEspeciales()
        {
            var necesidades = _necesidadEspecialService.ObtenerTodos();
            return Ok(necesidades);
        }

        // ================================ //
        // GET: api/NecesidadEspecial/{id}  //
        // ================================ //
        [HttpGet("{id}")]
        public ActionResult<NecesidadEspecial> GetNecesidadEspecial(Guid id)
        {
            var necesidad = _necesidadEspecialService.ObtenerPorId(id);
            if (necesidad == null) return NotFound();

            return Ok(necesidad);
        }

        // ================================ //
        // POST: api/NecesidadEspecial      //
        // ================================ //
        [HttpPost]
        public ActionResult<NecesidadEspecial> CreateNecesidadEspecial([FromBody] NecesidadEspecial necesidadEspecial)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_necesidadEspecialService.ExisteTipo(necesidadEspecial.NeeTipo))
            {
                return BadRequest(new { mensaje = "Ya existe una necesidad especial con ese tipo." });
            }

            var nueva = _necesidadEspecialService.Crear(necesidadEspecial);
            return CreatedAtAction(nameof(GetNecesidadEspecial), new { id = nueva.NeeId }, nueva);
        }

        // =================================== //
        // PUT: api/NecesidadEspecial/{id}      //
        // =================================== //
        [HttpPut("{id}")]
        public ActionResult<NecesidadEspecial> PutNecesidadEspecial(Guid id, [FromBody] NecesidadEspecial necesidadEspecialActualizada)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_necesidadEspecialService.ExisteTipo(necesidadEspecialActualizada.NeeTipo, id))
            {
                return BadRequest(new { mensaje = "Ya existe una necesidad especial con ese tipo." });
            }

            var actualizada = _necesidadEspecialService.Actualizar(id, necesidadEspecialActualizada);
            if (actualizada == null) return NotFound(new { mensaje = "La necesidad especial no existe." });

            return Ok(actualizada);
        }

        // ===================================== //
        // DELETE: api/NecesidadEspecial/{id}    //
        // ===================================== //
        [HttpDelete("{id}")]
        public IActionResult DeleteNecesidadEspecial(Guid id)
        {
            var eliminada = _necesidadEspecialService.Eliminar(id);
            if (!eliminada) return NotFound();

            return NoContent();
        }
    }
}
