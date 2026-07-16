namespace Sistema_Hospital.DTOs.Citas
{
    public class CitasCrearDTO
    {
        public DateTime FechaCita { get; set; }

        public string Motivo { get; set; }

        public int PacienteId { get; set; }

        public int DoctorId { get; set; }
    }
}
