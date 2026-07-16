using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Sistema_Hospital.DTOs.Doctor;
using Sistema_Hospital.DTOs.Especialidad;
using Sistema_Hospital.Service;

namespace Sistema_Hospital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EspecialidadController : ControllerBase
    {

        private readonly EspecialidadService _service;

        public EspecialidadController(EspecialidadService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ObtenerEspecialidad()
        {
            var especialidad = _service.ObtenerEspecialidad();

            if (!especialidad.Any())
            {
                return NoContent(); 
            }

            return Ok(especialidad);
        }

        [HttpPost]
        public IActionResult AgregarEspecialidad([FromBody] EspecialidadCrearDTO dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            var agregar = _service.AgregarEspecialidad(dto);

            return Ok(agregar);
        }


        [HttpPut("{id}")]
        public IActionResult ActualizarEspecialidad(int id, [FromBody] EspecialidadActualizarDTO dto)
        {
            var actualizar = _service.ActualizarEspecialidad(dto, id);

            if (!actualizar)
            {
                return NotFound();
            }

            return Ok(actualizar);





        }

        [HttpDelete("{id}")]
        public IActionResult EliminarEspialidad(int id)
        {
            if (id  < 0)
            {
                return NoContent();
            }

            var eliminar = _service.EliminarEspecialidad(id);

            if (!eliminar)
            {
                return BadRequest();
            }

            return Ok(eliminar);
        }


        [HttpGet("{id}")]
        public IActionResult BuscarEspecialidadId(int id)
        {
            if (id < 0)
            {
                return NoContent();
            }

            var BuscarId = _service.ObtenerEspecialidad(id);


            if(BuscarId == null)
            {
                return NoContent();
            }

            return Ok(BuscarId);
        }


    }
}
