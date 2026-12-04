using Domain.Entities.Institute;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Institute
{
    public class SectionConfigurations : IEntityTypeConfiguration<Section>
    {
        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Description).HasMaxLength(500);
            builder.Property(s => s.Capacity).IsRequired(false);

            builder.HasOne(s => s.AcademicLevel)
                .WithMany()
                .HasForeignKey(s => s.AcademicLevelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
