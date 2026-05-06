using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Models
{
    // OOP: Inheritance from DbContext
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed default doctor data
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Ahmed Raza", Specialization = "Cardiologist", Phone = "0300-1234567", Email = "ahmed@hms.com", Qualification = "MBBS, FCPS", IsAvailable = true },
                new Doctor { Id = 2, Name = "Sara Qureshi", Specialization = "Neurologist", Phone = "0321-9876543", Email = "sara@hms.com", Qualification = "MBBS, MD", IsAvailable = true },
                new Doctor { Id = 3, Name = "Imran Shah", Specialization = "Pediatrician", Phone = "0333-5551234", Email = "imran@hms.com", Qualification = "MBBS, DCH", IsAvailable = true }
            );
        }
    }
}
