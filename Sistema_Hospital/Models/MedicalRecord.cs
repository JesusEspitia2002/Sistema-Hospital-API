namespace Sistema_Hospital.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        public string Diagnostico { get; set; }

        public string Notas { get; set; }  

        public string Tratamiento { get; set; }

        public int CitaId { get; set; }

        public Cita Cita { get; set; }

    }
}
