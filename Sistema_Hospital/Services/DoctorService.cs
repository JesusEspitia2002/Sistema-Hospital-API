using Sistema_Hospital.Data;
using Sistema_Hospital.DTOs.Doctor;
using Sistema_Hospital.Models;

namespace Sistema_Hospital.Service
{
    public class DoctorService
    {
        private readonly HospitalDbContext _context;

        public DoctorService(HospitalDbContext context)
        {
            _context = context;
        }


        public List<DoctorDTO> ObtenerDoctor()
        {
            var Doctor = _context.Doctor.ToList();

            var dto = Doctor.Select(x => new DoctorDTO
            {
                Id = x.Id,
                NombreCompleto = x.NombreCompleto,
                Email = x.Email,
                Telefono = x.Telefono,
                NumeroLicencia = x.NumeroLicencia,

            }).ToList();

            return dto;
        }

        public bool AgregarDoctor(DoctorCrearDTO crear)
        {
            if (crear == null)
            {
                return false;
            }

            if (_context.Doctor.Any(c => c.NumeroLicencia == crear.NumeroLicencia)) 
            {
                return false;
            }

            var doctor = new Doctor
            {
               NombreCompleto = crear.NombreCompleto,
               Email = crear.Email,
               NumeroLicencia = crear.NumeroLicencia,
               Telefono= crear.Telefono,

            };

           
            _context.Doctor.Add(doctor);
            return _context.SaveChanges() > 0; 


        }

        public bool ActualizarDoctor(DoctorActualizarDTO actualizar,int id)       
        {
            if(actualizar == null) return false;

            var Ac = _context.Doctor.FirstOrDefault(A=> A.Id == id);

            if(Ac == null) return false;

            Ac.Email = actualizar.Email;
            Ac.Telefono = actualizar.Telefono;



            return _context.SaveChanges() > 0;

        }


        public bool EmilinarDoctorId(int id)
        {
     

            var borrar = _context.Doctor.FirstOrDefault(E => E.Id == id);

            if (borrar == null) return false;

            _context.Doctor.Remove(borrar);
            _context.SaveChanges();
            return true;



        }


        public DoctorDTO ObtenerDoctorId(int id)
        {
            if(id <= 0)
            {
                return null;
            }

            var obtenerId = _context.Doctor.FirstOrDefault(I => I.Id == id);

            if(obtenerId == null)
            {
                return null;

            }

            return new DoctorDTO
            {
                Id = obtenerId.Id,
                Email = obtenerId.Email,
                NumeroLicencia = obtenerId.NumeroLicencia,
                NombreCompleto = obtenerId.NombreCompleto,
                Telefono = obtenerId.Telefono
            };

            
        }

    }
}
