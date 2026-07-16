using System.ComponentModel.DataAnnotations;

namespace Sistema_Hospital.DTOs.Especialidad
{
    public class EspecialidadActualizarDTO
    {
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Descrpcion { get; set; }
    }
}
