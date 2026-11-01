using Domain.Common;

namespace Domain.Entities
{
    public class JournalLine : LedgerBaseEntity
    {
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public Guid JournalEntryId { get; set; }
        public JournalEntry JournalEntry { get; set; } = null!;
        public JournalLine(Guid instituteId, Guid? createdBy, Guid accountId, decimal debit, decimal credit)
        {

            if (this.Debit < 0)
            {
                throw new ArgumentException("Debit cannot be negative.", nameof(this.Debit));
            }

            if (this.Credit < 0)
            {
                throw new ArgumentException("Credit cannot be negative.", nameof(this.Credit));
            }

            if (this.Debit > 0 && this.Credit > 0)
            {
                throw new ArgumentException("Both Debit and Credit cannot be greater than zero at the same time.");
            }

            this.AccountId = accountId;
            this.Debit = debit;
            this.Credit = credit;
            this.InstituteId = instituteId;
            this.CreatedBy = createdBy;
        }
    }
}
