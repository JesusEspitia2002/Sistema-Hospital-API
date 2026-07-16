using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Paciente
{
    public class PacienteCrearDTO
    {



        [Required]
        public string? NombreCompleto { get; set; }

        [Required]
        public string? Documento { get; set; }

        [Required]
        public string? Telefono { get; set; }

        [Required]
        [EmailAddress]
        public string?Email { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }



    }
}
