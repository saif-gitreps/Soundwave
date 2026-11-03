using Domain.Common;

namespace Domain.Entities.Ledger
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

            if (Debit < 0)
            {
                throw new ArgumentException("Debit cannot be negative.", nameof(Debit));
            }

            if (Credit < 0)
            {
                throw new ArgumentException("Credit cannot be negative.", nameof(Credit));
            }

            if (Debit > 0 && Credit > 0)
            {
                throw new ArgumentException("Both Debit and Credit cannot be greater than zero at the same time.");
            }

            AccountId = accountId;
            Debit = debit;
            Credit = credit;
            InstituteId = instituteId;
            CreatedBy = createdBy;
        }
    }
}
