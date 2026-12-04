using Domain.Entities.Ledger;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Ledger
{
    public class JournalEntryConfigurations : IEntityTypeConfiguration<JournalEntry>
    {
        public void Configure(EntityTypeBuilder<JournalEntry> builder)
        {
            builder.ToTable("JournalEntries");
            builder.Property(x => x.Number).IsRequired();
            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);

            builder.HasMany(x => x.Lines)
                   .WithOne()
                   .HasForeignKey("JournalEntryId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.IsPosted).IsRequired();

            builder.HasIndex(x => new { x.InstituteId, x.Number }).IsUnique();
        }
    }
}
