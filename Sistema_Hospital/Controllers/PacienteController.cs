using Microsoft.AspNetCore.Mvc;
using Sistema_Hospital.DTOs.Paciente;
using Sistema_Hospital.Service;


namespace Sistema_Hospital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacienteController : ControllerBase
    {

        private readonly PacienteService _service;

        public PacienteController(PacienteService service)
        {
            _service = service;


        }


        [HttpGet]
        public IActionResult PacienteGet()
        {
            var obtener = _service.ObtenerPaciente();

            if (obtener == null || obtener.Count == 0)
            {
                return NotFound();
            }

            return Ok(obtener);
        }


        [HttpPost]

        public IActionResult CrearPaciente([FromBody] PacienteCrearDTO dto)
        {

            if(dto == null)
            {
                return BadRequest();
            }

            var crear = _service.AgregarPaciente(dto);

            return Ok(crear);
           


        }


        [HttpPut]
        public IActionResult ActualizarPaciente(string documento, [FromBody] PacienteActualizarPacienteDTO actualizar)
        {
            if (string.IsNullOrEmpty(documento)) return BadRequest();  
            if (actualizar == null) return BadRequest();

            var resultado = _service.ActualizarPaciente(actualizar, documento);  

            if (!resultado) return NotFound(); 

            return Ok(resultado);
        }


        [HttpDelete("{documento}")]
        public IActionResult EliminarPaciente(string documento)
        {
            if (string.IsNullOrEmpty(documento))
                return BadRequest();

            var resultado = _service.EliminarPacienteId(documento);

            if (!resultado)
                return NotFound();

            return Ok(resultado);
        }


        [HttpGet("{documento}")]
        public IActionResult ObtenerPorDocumento(string documento)
        {
          
            if (string.IsNullOrEmpty(documento))
                return BadRequest("El documento es requerido");

          
            var paciente = _service.ObtenerPacienteDocumento(documento);

          
            if (paciente == null)
                return NotFound("Paciente no encontrado");

    
            return Ok(paciente);
        }

    }
}