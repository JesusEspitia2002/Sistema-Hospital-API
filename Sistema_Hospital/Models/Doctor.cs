namespace Sistema_Hospital.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; }

        public string NumeroLicencia { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        public ICollection<Cita> Citas { get; } = new List<Cita>();

        public ICollection<Especialidad> Especialidados { get; set; } = new List<Especialidad>();
    }
}
