using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InstituteType = Domain.Entities.Institute.Institute;

namespace Infrastructure.Data.Configurations.Institute
{
    public class InstituteConfiguration : IEntityTypeConfiguration<InstituteType>
    {
        public void Configure(EntityTypeBuilder<InstituteType> builder)
        {
            builder.ToTable("Institutes");
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.EIIN).HasMaxLength(6).IsRequired();
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.PhoneNumber).HasMaxLength(40);
            builder.Property(x => x.EstablishedYear).HasMaxLength(100);
            builder.Property(x => x.Website).HasMaxLength(500);
            // what happens when we dont set a property here? 
            // ans: EF Core will use the default conventions to determine the column type and constraints
            builder.Property(x => x.Email).HasMaxLength(256);
            builder.Property(x => x.CurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        }
    }
}
