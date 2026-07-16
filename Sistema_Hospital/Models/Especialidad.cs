namespace Sistema_Hospital.Models
{
    public class Especialidad
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Descrpcion { get; set; }

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
