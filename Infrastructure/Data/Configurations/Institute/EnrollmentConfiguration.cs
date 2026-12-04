using Domain.Entities.Institute;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Institute
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");
            builder.Property(x => x.RollNumber).HasMaxLength(100).IsRequired();

            // One placement per student per academic year.
            builder.HasIndex(x => new { x.StudentId, x.AcademicYearId }).IsUnique();
        }
    }

}
