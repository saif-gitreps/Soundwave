using Domain.Common;

namespace Domain.Entities.Ledger
{
    public class AccountingPeriod : LedgerBaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public DateTime? ClosedAt { get; private set; }
        public Guid? ClosedBy { get; private set; }
        public bool IsClosed { get; private set; } = false;
        public AccountingPeriod(Guid instituteId, Guid? createdBy, string name, DateOnly startDate, DateOnly endDate)
            : base(instituteId, createdBy)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty or null.", nameof(name));
            }

            if (endDate < startDate)
            {
                throw new ArgumentException("End date cannot be earlier than start date.", nameof(endDate));
            }

            Name = name.Trim();
            StartDate = startDate;
            EndDate = endDate;
        }
        private AccountingPeriod() { }
        public void Close(Guid? closedBy)
        {
            if (IsClosed)
            {
                throw new InvalidOperationException("This accounting period is already closed.");
            }

            IsClosed = true;
            ClosedBy = closedBy;
            ClosedAt = DateTime.UtcNow;
        }
        //public void Reopen()
        //{
        //    // for later, it shall be permission based, only admin can reopen a closed period.
        //}
        public bool ContainsDate(DateOnly date)
        {
            return date >= StartDate && date <= EndDate;
        }

    }
}
