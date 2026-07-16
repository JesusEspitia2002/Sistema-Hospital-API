using Sistema_Hospital.Data;
using Sistema_Hospital.DTOs.Especialidad;
using Sistema_Hospital.Models;

namespace Sistema_Hospital.Service
{
    public class EspecialidadService
    {
        private readonly HospitalDbContext _context;

        public EspecialidadService(HospitalDbContext context)
        {
            _context = context;
        }

        public List<EspecialidadDTO> ObtenerEspecialidad()
        {
            var Especialidad = _context.Especialidad.ToList();

            var dto = Especialidad.Select(e => new EspecialidadDTO
            {
                Id = e.Id,
                Descrpcion = e.Descrpcion,
                Nombre = e.Nombre,
            }).ToList();

            return dto;
        }

        public bool AgregarEspecialidad(EspecialidadCrearDTO dto)
        {
            if (dto == null) return false;

            var especialidad = new Especialidad
            {
                Nombre = dto.Nombre,
                Descrpcion = dto.Descrpcion
            };

            _context.Especialidad.Add(especialidad);
            _context.SaveChanges();
            return true;
        }

        public bool ActualizarEspecialidad(EspecialidadActualizarDTO dto, int id)
        {
            if (dto == null) return false;

            var Ac = _context.Especialidad.FirstOrDefault(e => e.Id == id);

            if (Ac == null) return false;

            Ac.Nombre = dto.Nombre;
            Ac.Descrpcion = dto.Descrpcion;

            _context.SaveChanges();
            return true;
        }

        public bool EliminarEspecialidad(int id)
        {
            if (id == 0) return false;

            var borrar = _context.Especialidad.FirstOrDefault(b => b.Id == id);

            if (borrar == null) return false;

            _context.Especialidad.Remove(borrar);
            _context.SaveChanges();

            return true;
        }

        public EspecialidadDTO ObtenerEspecialidad(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            var buscarId = _context.Especialidad.FirstOrDefault(b => b.Id == id);

            if (buscarId == null)
            {
                return null;
            }

            return new EspecialidadDTO
            {
                Id = buscarId.Id,
                Nombre = buscarId.Nombre,
                Descrpcion = buscarId.Descrpcion
            };
        }
    }
}