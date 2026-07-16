using System.Data;

namespace Sistema_Hospital.Models
{
    public class Paciente
    {
        public int id { get; set; }

        public string NombreCompleto { get; set; }

        public string Documento { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        
        public DateTime FechaNacimiento { get; set; }


        public ICollection<Cita> citas { get; } = new List<Cita>();
    }

}
