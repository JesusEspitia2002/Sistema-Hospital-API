using Sistema_Hospital.Models;

namespace Sistema_Hospital.DTOs.Citas
{
    public class CitasDTO
    {
        public int Id { get; set; }

        public DateTime FechaCita { get; set; }

        public string Motivo { get; set; }

        public EstadoCita Estado { get; set; } // "Programada", "Completada", "Cancelada"

        public int PacienteId { get; set; }

        public int DoctorId { get; set; }
    }
}