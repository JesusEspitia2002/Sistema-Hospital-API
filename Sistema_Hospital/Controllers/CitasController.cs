using Microsoft.AspNetCore.Mvc;
using Sistema_Hospital.DTOs.Citas;
using Sistema_Hospital.Service;

namespace Sistema_Hospital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly CitasService _service;

        public CitasController(CitasService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ObtenerTodasCitas()
        {
            var citas = _service.ObtenerCitas();

            if (!citas.Any())
            {
                return NoContent();
            }

            return Ok(citas);
        }

        [HttpPost]
        public IActionResult AgregarCita([FromBody] CitasCrearDTO crear)
        {
            if (crear == null)
            {
                return BadRequest("El DTO de cita no puede ser nulo");
            }

            var resultado = _service.AgregarCita(crear);

            if (!resultado)
            {
                return BadRequest("No se pudo agregar la cita");
            }

            return Ok("Cita agregada exitosamente");
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID inválido");
            }

            var cita = _service.ObtenerCitaId(id);

            if (cita == null)
            {
                return NotFound("Cita no encontrada");
            }

            return Ok(cita);
        }

        [HttpPut("{citaId}")]
        public IActionResult ActualizarCita(int citaId, [FromBody] CitasActualizarDTO dto)
        {
            if (citaId <= 0)
            {
                return BadRequest("ID de cita inválido");
            }

            var resultado = _service.ActualizarCita(dto, citaId);

            if (!resultado)
            {
                return NotFound("Cita no encontrada");
            }

            return Ok("Cita actualizada exitosamente");
        }

        [HttpPatch("{id}/cancelar")]
        public IActionResult CancelarCita(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID inválido");
            }

            var resultado = _service.CancelarCitas(id);

            if (!resultado)
            {
                return NotFound("No se encontró una cita programada con ese Id");
            }

            return NoContent();
        }

        [HttpPatch("{id}/completar")]
        public IActionResult CompletarCita(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID inválido");
            }

            var resultado = _service.CompletarCita(id);

            if (!resultado)
            {
                return NotFound("No se encontró una cita programada con ese Id");
            }

            return NoContent();
        }

        [HttpGet("paciente/{pacienteId}")]
        public IActionResult ObtenerCitasPorPaciente(int pacienteId)
        {
            if (pacienteId <= 0)
            {
                return BadRequest("ID de paciente inválido");
            }

            var citas = _service.ObtenerCitasPorPaciente(pacienteId);

            if (!citas.Any())
            {
                return NoContent();
            }

            return Ok(citas);
        }

        [HttpGet("doctor/{doctorId}")]
        public IActionResult ObtenerCitasPorDoctor(int doctorId)
        {
            if (doctorId <= 0)
            {
                return BadRequest("ID de doctor inválido");
            }

            var citas = _service.ObtenerCitasPorDoctor(doctorId);

            if (!citas.Any())
            {
                return NoContent();
            }

            return Ok(citas);
        }
    }
}