using Microsoft.EntityFrameworkCore;
using Sistema_Hospital.Models;
using System.Reflection.Emit;

namespace Sistema_Hospital.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {

        }

        public DbSet<Cita> Cita { get; set; }
        public DbSet<Doctor> Doctor { get; set; }
        public DbSet<Especialidad> Especialidad { get; set; }
        public DbSet<MedicalRecord> MedicalRecord { get; set; }
        public DbSet<Paciente> Paciente { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Citas)
                .WithOne(c => c.Doctor)
                .HasForeignKey(c => c.DoctorId);

           
            modelBuilder.Entity<Paciente>()
                .HasMany(p => p.citas)  
                .WithOne(c => c.Paciente)
                .HasForeignKey(c => c.PacienteId);

      
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.MedicalRecord)
                .WithOne(m => m.Cita)
                .HasForeignKey<MedicalRecord>(m => m.CitaId);

            
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Especialidados)  
                .WithMany(e => e.Doctors);     
        }
    }
}