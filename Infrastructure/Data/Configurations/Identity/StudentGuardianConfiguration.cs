using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Identity
{
    public class StudentGuardianConfiguration : IEntityTypeConfiguration<StudentGuardian>
    {
        public void Configure(EntityTypeBuilder<StudentGuardian> builder)
        {
            builder.ToTable("StudentGuardians");
            builder.Property(x => x.Relationship).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(x => x.Student)
                   .WithMany(s => s.StudentGuardians)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Guardian)
                   .WithMany(g => g.StudentGuardians)
                   .HasForeignKey(x => x.GuardianId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.StudentId, x.GuardianId }).IsUnique();
        }
    }
}
