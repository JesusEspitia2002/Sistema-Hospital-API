using Sistema_Hospital.Data;
using Sistema_Hospital.DTOs.Citas;
using Sistema_Hospital.Models;

namespace Sistema_Hospital.Service
{
    public class CitasService
    {
        private readonly HospitalDbContext _context;

        public CitasService(HospitalDbContext context)
        {
            _context = context;
        }

        public List<CitasDTO> ObtenerCitas()
        {
            return _context.Cita
                .Select(c => new CitasDTO
                {
                    Id = c.Id,
                    FechaCita = c.FechaCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado,
                    PacienteId = c.PacienteId,
                    DoctorId = c.DoctorId
                })
                .ToList();
        }

        public CitasDTO ObtenerCitaId(int id)
        {
            if (id <= 0)
                return null;

            var cita = _context.Cita
                .FirstOrDefault(c => c.Id == id);

            if (cita == null)
                return null;

            return new CitasDTO
            {
                Id = cita.Id,
                FechaCita = cita.FechaCita,
                Motivo = cita.Motivo,
                Estado = cita.Estado,
                PacienteId = cita.PacienteId,
                DoctorId = cita.DoctorId
            };
        }

        public bool AgregarCita(CitasCrearDTO crear)
        {
            if (crear == null)
                return false;

            if (crear.FechaCita <= DateTime.Now)
                return false;

            if (string.IsNullOrWhiteSpace(crear.Motivo)
                || crear.Motivo.Length < 5)
                return false;

            bool pacienteExiste = _context.Paciente
                .Any(p => p.id == crear.PacienteId);

            if (!pacienteExiste)
                return false;

            bool doctorExiste = _context.Doctor
                .Any(d => d.Id == crear.DoctorId);

            if (!doctorExiste)
                return false;

            bool doctorOcupado = _context.Cita.Any(c =>
                c.DoctorId == crear.DoctorId &&
                c.FechaCita == crear.FechaCita &&
                c.Estado != EstadoCita.Cancelada);

            if (doctorOcupado)
                return false;

            bool pacienteOcupado = _context.Cita.Any(c =>
                c.PacienteId == crear.PacienteId &&
                c.FechaCita == crear.FechaCita &&
                c.Estado != EstadoCita.Cancelada);

            if (pacienteOcupado)
                return false;

            var cita = new Cita
            {
                FechaCita = crear.FechaCita,
                Motivo = crear.Motivo,
                PacienteId = crear.PacienteId,
                DoctorId = crear.DoctorId,
                Estado = EstadoCita.Programada
            };

            _context.Cita.Add(cita);

            return _context.SaveChanges() > 0;
        }

        public bool ActualizarCita(CitasActualizarDTO actualizar, int citaId)
        {
            if (actualizar == null || citaId <= 0)
                return false;

            if (actualizar.FechaCita <= DateTime.Now)
                return false;

            bool doctorExiste = _context.Doctor
                .Any(d => d.Id == actualizar.DoctorId);

            if (!doctorExiste)
                return false;

            var cita = _context.Cita
                .FirstOrDefault(c => c.Id == citaId);

            if (cita == null)
                return false;

            // ==========================================
            // RETO 1
            // Validar que la cita esté PROGRAMADA
            // ==========================================
            if (cita.Estado != EstadoCita.Programada)
                return false;

            // ==========================================
            // RETO 2
            // Validar que el doctor NO tenga OTRA cita
            // en la nueva fecha y hora (excluyendo citaId)
            // ==========================================
            bool doctorOcupado = _context.Cita
                .Any(c => c.Id != citaId
                        && c.DoctorId == actualizar.DoctorId
                        && c.FechaCita == actualizar.FechaCita
                        && c.Estado == EstadoCita.Programada);

            if (doctorOcupado)
                return false;

            // ==========================================
            // RETO 3
            // Validar que el paciente NO tenga OTRA cita
            // en la nueva fecha y hora (excluyendo citaId)
            // ==========================================
            bool pacienteOcupado = _context.Cita
                .Any(c => c.Id != citaId
                        && c.PacienteId == cita.PacienteId
                        && c.FechaCita == actualizar.FechaCita
                        && c.Estado == EstadoCita.Programada);

            if (pacienteOcupado)
                return false;

            cita.FechaCita = actualizar.FechaCita;
            cita.DoctorId = actualizar.DoctorId;

            return _context.SaveChanges() > 0;
        }

        public bool CancelarCitas(int citaId)
        {
            // Validación del parámetro
            if (citaId <= 0)
                return false;

            // Buscar la cita en la base de datos
            var cita = _context.Cita.FirstOrDefault(c => c.Id == citaId);

            // Validar que la cita existe
            if (cita == null)
                return false;

            // Validar que la cita está en estado Programada
            if (cita.Estado != EstadoCita.Programada)
                return false;

            // Cambiar el estado
            cita.Estado = EstadoCita.Cancelada;

            // Guardar cambios y retornar el resultado
            return _context.SaveChanges() > 0;
        }


        public bool CompletarCita(int citaId)
        {
            // Validación del parámetro
            if (citaId <= 0)
                return false;

            // Buscar la cita en la base de datos
            var cita = _context.Cita.FirstOrDefault(c => c.Id == citaId);

            // Validar que la cita existe
            if (cita == null)
                return false;

            // Validar que la cita está en estado Programada
            if (cita.Estado != EstadoCita.Programada)
                return false;

            // Cambiar el estado
            cita.Estado = EstadoCita.Completada;

            // Guardar cambios y retornar el resultado
            return _context.SaveChanges() > 0;
        }


        public List<CitasDTO> ObtenerCitasPorPaciente(int pacienteId)
        {
            var citasDelPaciente = _context.Cita
                .Where(c => c.PacienteId == pacienteId)
                .Select(c => new CitasDTO
                {
                    Id = c.Id,
                    FechaCita = c.FechaCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado,
                    PacienteId = c.PacienteId,
                    DoctorId = c.DoctorId
                })
                .ToList();

            return citasDelPaciente;
        }


        public List<CitasDTO> ObtenerCitasPorDoctor(int doctorId)
        {
            var citasPorDoctor = _context.Cita
                .Where(c => c.DoctorId == doctorId)
                .Select(c => new CitasDTO
                {
                    Id = c.Id,
                    FechaCita = c.FechaCita,
                    Motivo = c.Motivo,
                    Estado = c.Estado,
                    PacienteId = c.PacienteId,
                    DoctorId = c.DoctorId
                })
                .ToList();

            return citasPorDoctor;
        }


    }
    }
