using Domain.Common;

namespace Domain.Entities.Ledger
{
    public class JournalLine : LedgerBaseEntity
    {
        // here setter is set to private because we don't want to allow changing the account, debit, or credit after creation. If you need to change these values, you should create a new journal line instead.
        // Otherwise line.Debit = -50 still bypasses everything. 
        // private means that only the JournalLine class itself can change these properties, which is what we want.
        public Guid AccountId { get; private set; }
        public Account Account { get; private set; } = null!;
        public decimal Debit { get; private set; }
        public decimal Credit { get; private set; }
        public Guid JournalEntryId { get; private set; }
        public JournalEntry JournalEntry { get; private set; } = null!;
        /*
            We are setting the constructor to internal because we want to restrict the creation of
            JournalLine instances to within the same assembly.
            This is a common practice in domain-driven design to enforce invariants and encapsulate the creation logic.
            By making the constructor internal, we ensure that JournalLine instances can only be created by classes within the same assembly,
            such as the JournalEntry class, which is responsible for managing its lines.
            and by same assembly in simple terms means that the JournalLine class can only be instantiated by other classes that are part of the same project or library, not from external projects or libraries.
           
            Read carefully:
            Once AddLine exists, the JournalLine constructor should be internal instead of public. 
            Then the only way to create a line is through its entry, 
            so nobody can build a line pointing at an entry that doesn’t know about it. 
            Everything is in the same Domain assembly, so internal works for JournalEntry. Your tests will go through AddLine, 
            which is how the code should be used anyway.
        */
        internal JournalLine(Guid journalEntryId, Guid instituteId, Guid? createdBy, Guid accountId, decimal debit, decimal credit) : base(instituteId, createdBy)
        {
            if (journalEntryId == Guid.Empty)
                throw new ArgumentException("JournalEntryId is required.", nameof(journalEntryId));

            if (accountId == Guid.Empty)
                throw new ArgumentException("AccountId is required.", nameof(accountId));

            JournalEntryId = journalEntryId;

            if (debit < 0)
                throw new ArgumentException("Debit cannot be negative.", nameof(debit));

            if (credit < 0)
                throw new ArgumentException("Credit cannot be negative.", nameof(credit));

            if (debit > 0 && credit > 0)
                throw new ArgumentException("A journal line cannot have both debit and credit amounts greater than zero.");

            if (debit == 0 && credit == 0)
                throw new ArgumentException("A journal line must have either a debit or credit amount greater than zero.");


            // We reject debit or credit amounts with more than two decimal places. This is a common requirement in accounting systems to
            // ensure that monetary values are represented accurately and consistently.

            int debitDecimalPlaces = BitConverter.GetBytes(decimal.GetBits(debit)[3])[2];
            int creditDecimalPlaces = BitConverter.GetBytes(decimal.GetBits(credit)[3])[2];

            if (debitDecimalPlaces > 2 || creditDecimalPlaces > 2)
            {
                throw new ArgumentException("Debit and Credit amounts cannot have more than two decimal places.");
            }

            AccountId = accountId;
            Debit = debit;
            Credit = credit;
        }

        private JournalLine() { }
    }
}
