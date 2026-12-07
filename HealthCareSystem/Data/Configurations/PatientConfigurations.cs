using HealthCareSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCareSystem.Data.Configurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.DateOfBirth)
                   .HasColumnType("date");

            // الحذف المنطقي: أي Patient متحذف بيختفي من كل الاستعلامات أوتوماتيك
            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
