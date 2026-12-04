using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Identity
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");
            builder.ConfigureBaseUser();

            builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.BaseSalary).HasPrecision(18, 2);
            builder.Property(x => x.Allowances).HasPrecision(18, 2);
            builder.Ignore(x => x.GrossSalary);

            builder.HasIndex(x => new { x.InstituteId, x.EmployeeId }).IsUnique();
        }
    }

}