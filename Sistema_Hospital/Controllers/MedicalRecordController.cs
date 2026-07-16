using Microsoft.AspNetCore.Mvc;
using Sistema_Hospital.DTOs.MedicalRecord;
using Sistema_Hospital.Service;

namespace Sistema_Hospital.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalRecordController : ControllerBase
    {
        private readonly MedicalRecordService _service;

        public MedicalRecordController(MedicalRecordService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var historias = _service.ObtenerTodasHistorias();

            if (!historias.Any())
            {
                return NoContent();
            }

            return Ok(historias);
        }

        [HttpGet("cita/{citaId}")]
        public IActionResult GetByCitaId(int citaId)
        {
            if (citaId <= 0)
            {
                return BadRequest("ID de cita inválido");
            }

            var historia = _service.ObtenerHistoriaPorCita(citaId);

            if (historia == null)
            {
                return NotFound("Historia clínica no encontrada");
            }

            return Ok(historia);
        }

        [HttpPost]
        public IActionResult Create([FromBody] MedicalRecordCrearDTO medicalRecordDto)
        {
            if (medicalRecordDto == null)
            {
                return BadRequest("El DTO no puede ser nulo");
            }

            var resultado = _service.AgregarHistoria(medicalRecordDto);

            if (!resultado)
            {
                return BadRequest("No se pudo crear la historia clínica");
            }

            return CreatedAtAction(
                nameof(GetByCitaId),
                new { citaId = medicalRecordDto.CitaId },
                new { mensaje = "Historia clínica creada exitosamente" });
        }
    }
}