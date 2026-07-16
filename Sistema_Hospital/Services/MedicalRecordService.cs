using Sistema_Hospital.Data;
using Sistema_Hospital.DTOs.MedicalRecord;
using Sistema_Hospital.Models;

namespace Sistema_Hospital.Service
{
    public class MedicalRecordService
    {
        private readonly HospitalDbContext _context;
        public MedicalRecordService(HospitalDbContext context)
        {
            _context = context;
        }

        public bool AgregarHistoria(MedicalRecordCrearDTO medicalRecordDto)
        {
            // Validar DTO
            if (medicalRecordDto == null)
            {
                return false;
            }

            // Validar CitaId
            if (medicalRecordDto.CitaId <= 0)
            {
                return false;
            }

            // Buscar la cita
            var cita = _context.Cita
                .FirstOrDefault(c => c.Id == medicalRecordDto.CitaId);

            if (cita == null)
            {
                return false;
            }

           if(cita.Estado != EstadoCita.Completada)
            {
                return false;
            }



            // Validar relación 1:1
            bool existeMedicalRecord = _context.MedicalRecord
                .Any(m => m.CitaId == medicalRecordDto.CitaId);

            if (existeMedicalRecord)
            {
                return false;
            }

            // Crear MedicalRecord
            var medicalRecord = new MedicalRecord
            {
                Diagnostico = medicalRecordDto.Diagnostico,
                Notas = medicalRecordDto.Notas,
                Tratamiento = medicalRecordDto.Tratamiento,
                CitaId = medicalRecordDto.CitaId
            };

            _context.MedicalRecord.Add(medicalRecord);

            return _context.SaveChanges() > 0;
        }


        public MedicalRecordDTO ObtenerHistoriaPorCita(int citaId)
        {
            // Validar ID
            if (citaId <= 0)
                return null;

            var obtener = _context.MedicalRecord.FirstOrDefault(m => m.CitaId == citaId);

            if (obtener == null)
                return null;

            // ✅ RETORNAR DTO, NO LA ENTIDAD
            return new MedicalRecordDTO
            {
                Id = obtener.Id,
                Diagnostico = obtener.Diagnostico,
                Notas = obtener.Notas,
                Tratamiento = obtener.Tratamiento,
                CitaId = obtener.CitaId
            };
        }

        public List<MedicalRecordDTO> ObtenerTodasHistorias()
        {
            var obtener = _context.MedicalRecord.ToList();

           var dto = obtener.Select(x => new MedicalRecordDTO
           {
               Id = x.Id,
               Diagnostico = x.Diagnostico,
               Notas = x.Notas,
               CitaId= x.CitaId,
               Tratamiento = x.Tratamiento,
               
             
           }).ToList();


            return dto;
        }

    }
}
