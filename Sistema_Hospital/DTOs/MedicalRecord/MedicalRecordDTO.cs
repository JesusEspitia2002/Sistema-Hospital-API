namespace Sistema_Hospital.DTOs.MedicalRecord
{
    public class MedicalRecordDTO
    {
        public int Id { get; set; }
        public string Diagnostico { get; set; }

        public string Notas { get; set; }

        public string Tratamiento { get; set; }

        public int CitaId { get; set; }
    }
}
