using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Institute;
using Domain.Entities.Ledger;
using Domain.Interfaces;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    internal class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        private readonly ICurrentUser _currentUser;
        private readonly ICurrentTenant _currentTenant;
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUser currentUser,
            ICurrentTenant currentTenant
            ) : base(options)
        {
            _currentUser = currentUser;
            _currentTenant = currentTenant;
        }

        // Institue
        public DbSet<Institute> Institutes => Set<Institute>();
        public DbSet<AcademicLevel> AcademicLevels => Set<AcademicLevel>();
        public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        // Identities
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Guardian> Guardians => Set<Guardian>();
        public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();

        // Ledger
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<AccountingPeriod> AccountingPeriods => Set<AccountingPeriod>();
        public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
        public DbSet<JournalLine> JournalLines => Set<JournalLine>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // changing the Identity table names to be more simple and clear for me.
            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

            // here we are adding the tenantId has foreign key to the ApplicationUser table, so that we can filter the users by tenantId.
            builder.Entity<ApplicationUser>(b =>
            {
                b.HasIndex(u => u.InstituteId);
                b.HasOne<Institute>()
                 .WithMany()
                 .HasForeignKey(u => u.InstituteId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // we know that all the entities that implement ITenantEntity will also implement BaseEntity,
            // so we can filter the entities that implement ITenantEntity by filtering the entities that
            // implement BaseEntity and then checking if they implement ITenantEntity.

            var entityTypes = builder.Model.GetEntityTypes()
            .Where(t => t.BaseType == null && typeof(BaseEntity).IsAssignableFrom(t.ClrType))
            .ToList();

            foreach (var entityType in entityTypes)
            {
                var clrType = entityType.ClrType;

                // Every tenant-owned table gets a real FK to Institutes.
                if (typeof(ITenantEntity).IsAssignableFrom(clrType))
                {
                    builder.Entity(clrType)
                        .HasOne(typeof(Institute))
                        .WithMany()
                        .HasForeignKey(nameof(ITenantEntity.InstituteId))
                        .OnDelete(DeleteBehavior.Restrict);
                }
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSucces)
        {
            ApplyCustomRules();

            return base.SaveChanges(acceptAllChangesOnSucces);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSucces, CancellationToken cancellationToken = default)
        {
            ApplyCustomRules();
            return base.SaveChangesAsync(acceptAllChangesOnSucces, cancellationToken);
        }

        private void ApplyCustomRules()
        {

            var now = DateTime.UtcNow;
            var userId = _currentUser.UserId;
            var tenantId = _currentTenant.InstituteId;

            foreach (var entry in ChangeTracker.Entries().ToList())
            {
                // Rule 1: For create, and update, we modify according to our IAuditable interface.

                if (entry.Entity is IAuditable auditable)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditable.CreatedAt = now;
                            auditable.CreatedBy = userId;
                            break;

                        case EntityState.Modified:
                            entry.Property(nameof(IAuditable.CreatedAt)).IsModified = false;
                            entry.Property(nameof(IAuditable.CreatedBy)).IsModified = false;
                            auditable.UpdatedAt = now;
                            auditable.UpdatedBy = userId;
                            break;

                        // Soft delete for domain entities (users are left to Identity).
                        // this is done because during delete we can just call dbContext.Remove(entity) and it will be soft deleted instead of hard deleted.
                        // we dont have to add different methods for soft delete and hard delete. we can just use the same Remove method and it will be soft deleted.

                        case EntityState.Deleted when entry.Entity is BaseEntity:
                            entry.State = EntityState.Modified;
                            auditable.IsActive = false;
                            auditable.DeletedAt = now;
                            auditable.DeletedBy = userId;
                            break;
                    }
                }

                // the below thing is done so that we can automatically set the InstituteId for the entities that implement ITenantEntity interface.
                if (entry.Entity is ITenantEntity tenantEntity)
                {
                    switch (entry.State)
                    {
                        // 
                        case EntityState.Added:
                            if (tenantEntity.InstituteId == Guid.Empty)
                            {
                                tenantEntity.InstituteId = tenantId
                                    ?? throw new InvalidOperationException(
                                        "No institute in context. Set InstituteId explicitly when saving as a developer or background job.");
                            }
                            else if (tenantId.HasValue && tenantEntity.InstituteId != tenantId.Value)
                            {
                                throw new InvalidOperationException("Cannot create data for another institute.");
                            }
                            break;

                        case EntityState.Modified:
                            // This is done to prevent the InstituteId from being modified after it has been set.
                            // This is important because we want to make sure that the entity always belongs to the same tenant.
                            // and that institute id can never be modified
                            entry.Property(nameof(ITenantEntity.InstituteId)).IsModified = false;
                            break;
                    }
                }
            }

        }
    }
}
