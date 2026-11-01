namespace Domain.Common
{
    public abstract class LedgerBaseEntity
    {
        public Guid Id { get; protected set; }
        public Guid InstituteId { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public Guid? CreatedBy { get; protected set; }
    }
}
