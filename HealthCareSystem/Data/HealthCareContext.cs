using HealthCareSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HealthCareSystem.Data
{
    public class HealthCareContext : DbContext
    {
        public HealthCareContext(DbContextOptions<HealthCareContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // كل الـ IEntityTypeConfiguration الموجودة في الـ assembly بتتطبق أوتوماتيك
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Many-to-Many: Patient <-> Doctor من خلال Appointment
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Doctors)
                .WithMany(d => d.Patients)
                .UsingEntity<Appointment>(
                    right => right.HasOne(a => a.Doctor)
                                  .WithMany(d => d.Appointments)
                                  .HasForeignKey(a => a.DoctorId)
                                  .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne(a => a.Patient)
                                .WithMany(p => p.Appointments)
                                .HasForeignKey(a => a.PatientId)
                                .OnDelete(DeleteBehavior.Restrict),
                    join =>
                    {
                        join.ToTable("Appointments");
                    });
        }
    }
}
