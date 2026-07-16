namespace Sistema_Hospital.Models
{
    public enum EstadoCita
    {
        Programada,
        Completada,
        Cancelada
    }


    public class Cita
    {
        public int Id { get; set; }

        public DateTime FechaCita { get; set; }

        public string Motivo { get; set; }

        public EstadoCita Estado {  get; set; }


        public int PacienteId { get; set; }

        public int DoctorId { get; set; }

        public Paciente Paciente { get; set; }

        public Doctor Doctor { get; set; }

        public MedicalRecord MedicalRecord { get; set; }


    }
}
