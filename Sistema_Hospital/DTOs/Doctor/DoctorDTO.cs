using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Doctor
{
    public class DoctorDTO
    {
        public int Id { get; set; }

        [Required]
        public string NombreCompleto { get; set; }
        [Required]
        public string NumeroLicencia { get; set; }
        [MaxLength(10)]
        public string Telefono { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }
}
