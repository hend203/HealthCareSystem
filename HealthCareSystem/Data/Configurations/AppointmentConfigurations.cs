using HealthCareSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCareSystem.Data.Configurations
{
    public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(a => a.AppointmentDate)
                   .HasColumnType("datetime2");

            // نفس المريض + نفس الدكتور + نفس التاريخ = ميعاد واحد بس
            // HasFilter عشان لو الحجز اتحذف منطقياً نقدر نضيفه تاني
            builder.HasIndex(a => new { a.PatientId, a.DoctorId, a.AppointmentDate })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}
