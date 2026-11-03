using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Institute;
using Domain.Interfaces;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    internal class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        // the reason why we have ICurrentUser and ICurrentTenant here is
        // because we want to use them in our SaveChanges method to automatically set the CreatedBy, UpdatedBy, DeletedBy
        // fields in our entities that implement IAuditable interface.
        // The actual value the current user and tenant is coming from the cookie of the request.
        // the userId is already set in the Claims and tenantId is what we set in the applicationClaimsFactory
        // when we create the ClaimsPrincipal for the user. So we can get the current user and tenant from the ClaimsPrincipal.
        // this gets passed to the ApplicationDbContext via DI in the Program.cs.

        /*
        Read the below stuffs carefully:
        
        The values of ICurrentUser and ICurrentTenant come from the logged-in user’s cookie. 
        The chain has five links, and two of them are code you haven’t written yet.
        The flow

        1. At login, Identity builds the user’s claims. When someone signs in, SignInManager creates a ClaimsPrincipal: a list of facts about the user. It includes their user id (as the NameIdentifier claim) and their roles automatically. The institute_id claim isn’t automatic. It comes from the custom claims factory in the zip (AppUserClaimsPrincipalFactory), which reads ApplicationUser.InstituteId and adds it. That’s where the tenant value is first created.

        2. Those claims are saved in the auth cookie. ASP.NET encrypts and signs the claims into a cookie and sends it to the browser. Nothing about the current user or tenant is stored in memory on the server between requests.

        3. On every request, the cookie becomes HttpContext.User. The browser sends the cookie back, app.UseAuthentication() decrypts it, and the claims are available again as HttpContext.User. That’s why UseAuthentication() has to run before UseAuthorization() in Program.cs.

        4. CurrentUserService reads the claims. This is the Web-layer class that implements both interfaces:

            public Guid? UserId       => ReadGuidClaim(ClaimTypes.NameIdentifier);
            public Guid? InstituteId  => ReadGuidClaim(AppClaimTypes.InstituteId);

        It gets HttpContext through IHttpContextAccessor, finds the claim, and parses it into a Guid. If there’s no claim (not logged in, or a developer), it returns null.

        5. Dependency injection plugs it in. In Program.cs you register it:

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<CurrentUserService>();
            builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUserService>());
            builder.Services.AddScoped<ICurrentTenant>(sp => sp.GetRequiredService<CurrentUserService>());

            When a request needs an ApplicationDbContext, DI sees that its constructor wants an ICurrentUser and an ICurrentTenant, creates a CurrentUserService, and passes it in. Those two lines that forward to the same class make both interfaces resolve to one object.

            The picture
            Login  → claims (user id, roles, institute_id) → cookie
            Request → cookie → HttpContext.User → CurrentUserService → ApplicationDbContext
            Details worth knowing
            Scoped means one per request. Each request gets its own CurrentUserService and its own ApplicationDbContext, so two users at the same moment can never see each other’s tenant. This is also why the filter reads the tenant from the context instead of a captured value.
            No database call is needed. The values come straight from the cookie, so reading them is free.
            A claim is only as fresh as the cookie. If you change a user’s InstituteId or roles in the database, their existing cookie still carries the old values until they log in again, or until you refresh it (Identity’s security stamp validation does that periodically).
            The value can be null in three cases: the person isn’t logged in (including during the login request itself), they’re a developer with no institute, or it’s code that runs outside a web request, like a background job or a seeder. The context treats null as “no tenant”, so for those cases you set InstituteId explicitly.
            The cookie is the source of truth, never the request body. Don’t read an institute id from a form field or a URL parameter, because a user could change it. The claim is signed, so the user can’t alter it.

            Since you’re staying manual with your queries, you’ll use the same ICurrentTenant in your handlers and services: you inject it and pass _currentTenant.InstituteId into the Where conditions we wrote. It’s the same value, just used directly instead of through filters.
         
            Now if we hadn't added this in the dbContext, then we have to add a claims or cookie decoder in every single query we write, 
            which is a lot of work and also error-prone. So this is the best way to do it.
         */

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

        public DbSet<Institute> Institutes => Set<Institute>();
        public DbSet<AcademicLevel> AcademicLevels => Set<AcademicLevel>();
        public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Guardian> Guardians => Set<Guardian>();
        public DbSet<StudentGuardian> StudentGuardians => Set<StudentGuardian>();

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
