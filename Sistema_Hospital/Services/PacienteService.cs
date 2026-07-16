using Microsoft.AspNetCore.Mvc;
using Sistema_Hospital.Data;
using Sistema_Hospital.DTOs.Paciente;
using Sistema_Hospital.Models;


namespace Sistema_Hospital.Service
{
    public class PacienteService
    {
        private readonly HospitalDbContext _context;


        public PacienteService(HospitalDbContext context)
        {
            _context = context;
        }

        public List<PacienteDTO> ObtenerPaciente()
        {
            var pacientes = _context.Paciente.ToList();

            var dto = pacientes.Select(c => new PacienteDTO
            {
                id = c.id,
                NombreCompleto = c.NombreCompleto,
                Documento = c.Documento,
                Telefono = c.Telefono,
                Email = c.Email,
                FechaNacimiento = c.FechaNacimiento
            }).ToList();

            return dto;
        }

        public bool AgregarPaciente(PacienteCrearDTO crear)
        {
            if (crear == null)
                return false;

            if (_context.Paciente.Any(c => c.Documento == crear.Documento))
                return false;

            var paciente = new Paciente
            {
                NombreCompleto = crear.NombreCompleto,
                Documento = crear.Documento,
                Telefono = crear.Telefono,
                Email = crear.Email,
                FechaNacimiento = crear.FechaNacimiento
            };

            _context.Paciente.Add(paciente);


            return _context.SaveChanges() > 0;
        }

        public bool ActualizarPaciente(PacienteActualizarPacienteDTO actualizar, string documento)
        {
            if (actualizar == null) return false; 

            var Ac = _context.Paciente.FirstOrDefault(A => A.Documento == documento);

            if (Ac == null) return false;

            Ac.Email = actualizar.Email;
            Ac.Telefono = actualizar.Telefono;



            return _context.SaveChanges() > 0;

        }


        public bool EliminarPacienteId(string documento)
        {
            if (documento == null) return false;

            var eliminar = _context.Paciente.FirstOrDefault(a => a.Documento == documento);

            if (eliminar == null) return false;

            _context.Paciente.Remove(eliminar);

            return _context.SaveChanges() > 0;

        }



        public PacienteDTO ObtenerPacienteDocumento(string documento)
        {
       
            if (string.IsNullOrEmpty(documento))
                return null;

          
            var paciente = _context.Paciente.FirstOrDefault(d => d.Documento == documento);

            if (paciente == null)
                return null;

            
            return new PacienteDTO
            {
                Documento = paciente.Documento,
                Email = paciente.Email,
                Telefono = paciente.Telefono,
                NombreCompleto = paciente.NombreCompleto,
                
            };
        }


        


       

    }
}

