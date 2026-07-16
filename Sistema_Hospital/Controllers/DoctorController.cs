using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Sistema_Hospital.DTOs.Doctor;
using Sistema_Hospital.Service;

namespace Sistema_Hospital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {

        private readonly DoctorService _Service;


        public DoctorController(DoctorService service) 
        {
         _Service = service;
        }


        [HttpGet]
        public IActionResult ObtenerTodoDoctor()
        {
            var doctores = _Service.ObtenerDoctor();

            if (!doctores.Any())
            {
                return NoContent(); // 204 No Content
            }

            return Ok(doctores);
        }

        [HttpPost]
        public IActionResult AgregarDoctor([FromBody]DoctorCrearDTO dto)
        {
            if(dto == null)
            {
                return BadRequest();
            }

            var crear = _Service.AgregarDoctor(dto);

            return Ok(crear);
        }

      
        [HttpPut("{id}")]
        public IActionResult ActualizarDoctor(int id, [FromBody] DoctorActualizarDTO dto)
        {
            var doctorActualizado = _Service.ActualizarDoctor(dto,id);

            if (!doctorActualizado)
            {
                return NotFound($"No se encontró un doctor con ID {id}");
            }

            return Ok(doctorActualizado); 
        }


        [HttpDelete("{id}")]
        public IActionResult EliminarDoctor(int id)
        {
            if(id < 0)
            {
                return BadRequest();
            }

            var eliminar = _Service.EmilinarDoctorId(id);

            if(!eliminar)
            {
                return BadRequest();
            }

            return Ok(eliminar);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerDoctorId([FromRoute] int id)
        {
            if(id < 0)
            {
                return BadRequest();
            }

            var obtener = _Service.ObtenerDoctorId(id);

            if(obtener == null)
            {
                return BadRequest();
            }

            return Ok(obtener);
        }







    }
}
