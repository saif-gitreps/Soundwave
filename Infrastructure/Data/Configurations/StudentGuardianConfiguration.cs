using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class StudentGuardianConfiguration : IEntityTypeConfiguration<StudentGuardian>
    {
        public void Configure(EntityTypeBuilder<StudentGuardian> builder)
        {
            builder.ToTable("StudentGuardians");
            builder.Property(x => x.Relationship).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(x => new { x.StudentId, x.GuardianId }).IsUnique();
        }
    }
}
