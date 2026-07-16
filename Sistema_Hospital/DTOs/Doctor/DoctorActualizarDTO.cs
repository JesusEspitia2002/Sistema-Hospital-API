using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Doctor
{
    public class DoctorActualizarDTO
    {

        [MaxLength(10)]
        public string Telefono { get; set; }

        [EmailAddress]
        public string Email { get; set; }

    }
}
