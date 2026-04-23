using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using InstitutoBackend.Models;
using InstitutoBackend.Services;

namespace InstitutoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentoController : ControllerBase
    {
        private readonly IDepartamentoService _departamentoService;

        public DepartamentoController(IDepartamentoService departamentoService)
        {
            _departamentoService = departamentoService;
        }

        // =========================== //
        // GET: api/Departamento       //
        // =========================== //
        [HttpGet]
        public ActionResult<List<Departamento>> GetDepartamentos()
        {
            var departamentos = _departamentoService.ObtenerTodos();
            return Ok(departamentos);
        }

        // =========================== //
        // GET: api/Departamento/{id}  //
        // =========================== //
        [HttpGet("{id}")]
        public ActionResult<Departamento> GetDepartamento(Guid id)
        {
            var departamento = _departamentoService.ObtenerPorId(id);
            if (departamento == null) return NotFound();

            return Ok(departamento);
        }

        // =========================== //
        // POST: api/Departamento      //
        // =========================== //
        [HttpPost]
        public ActionResult<Departamento> CreateDepartamento([FromBody] Departamento departamento)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_departamentoService.ExisteNombre(departamento.DepNombre))
            {
                return BadRequest(new { mensaje = "Ya existe un departamento con ese nombre." });
            }

            var nuevo = _departamentoService.Crear(departamento);
            return CreatedAtAction(nameof(GetDepartamento), new { id = nuevo.DepId }, nuevo);
        }

        // ============================== //
        // PUT: api/Departamento/{id}      //
        // ============================== //
        [HttpPut("{id}")]
        public ActionResult<Departamento> PutDepartamento(Guid id, [FromBody] Departamento departamentoActualizado)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_departamentoService.ExisteNombre(departamentoActualizado.DepNombre, id))
            {
                return BadRequest(new { mensaje = "Ya existe un departamento con ese nombre." });
            }

            var actualizado = _departamentoService.Actualizar(id, departamentoActualizado);
            if (actualizado == null) return NotFound(new { mensaje = "El departamento no existe." });

            return Ok(actualizado);
        }

        // ================================ //
        // DELETE: api/Departamento/{id}    //
        // ================================ //
        [HttpDelete("{id}")]
        public IActionResult DeleteDepartamento(Guid id)
        {
            var eliminado = _departamentoService.Eliminar(id);
            if (!eliminado) return NotFound();

            return NoContent();
        }
    }
}
