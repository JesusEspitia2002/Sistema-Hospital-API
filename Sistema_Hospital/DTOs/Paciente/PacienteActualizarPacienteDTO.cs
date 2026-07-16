using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Paciente
{
    public class PacienteActualizarPacienteDTO
    {

        [Required]

        [MaxLength(10)]
        public string Telefono { get; set; }

        [Required]

        [EmailAddress]
        public string Email { get; set; }

       // public string Documento { get; set; }

       

    }
}
