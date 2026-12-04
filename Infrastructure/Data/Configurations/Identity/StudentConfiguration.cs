using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Identity
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.ConfigureBaseUser();

            builder.Property(x => x.AdmissionNumber).HasMaxLength(200).IsRequired();
            builder.HasIndex(x => new { x.InstituteId, x.AdmissionNumber }).IsUnique();
        }
    }
}
