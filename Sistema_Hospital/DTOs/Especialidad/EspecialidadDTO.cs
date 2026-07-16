using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Especialidad
{
    public class EspecialidadDTO
    {

        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Descrpcion { get; set; }
    }
}
