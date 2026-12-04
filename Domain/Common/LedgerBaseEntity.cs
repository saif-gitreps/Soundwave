using Domain.Interfaces;

namespace Domain.Common
{
    public abstract class LedgerBaseEntity : ITenantEntity
    {
        public Guid Id { get; protected set; }
        public Guid InstituteId { get; set; }
        public DateTime CreatedAt { get; protected set; }
        public Guid? CreatedBy { get; protected set; }
        public LedgerBaseEntity(Guid instituteId, Guid? createdBy)
        {
            if (instituteId == Guid.Empty)
            {
                throw new ArgumentException("InstituteId is required.", nameof(instituteId));
            }

            Id = Guid.NewGuid();
            InstituteId = instituteId;
            CreatedAt = DateTime.UtcNow;
            CreatedBy = createdBy;
        }

        // this is called constructor overloading, and we are using it to have a constructor
        // that takes parameters for our domain logic,
        // and a parameterless constructor for EF Core to use when it creates instances of our entities from the database.
        protected LedgerBaseEntity() { }
    }
}
