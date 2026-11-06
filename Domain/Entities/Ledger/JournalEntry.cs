using Domain.Common;

namespace Domain.Entities.Ledger
{
    public class JournalEntry : LedgerBaseEntity
    {
        // this journal entry number is unique within the institute and is used to identify the journal entry
        public int Number { get; private set; }
        public DateOnly Date { get; private set; }
        public string? Description { get; private set; }
        private readonly List<JournalLine> _lines = new List<JournalLine>();
        public IReadOnlyCollection<JournalLine> Lines => _lines;
        // each journal entry must have at least one debit and one credit line,
        // and the total debits must equal the total credits
        public JournalEntry(Guid instituteId, Guid? createdBy, int number, DateOnly date, string? description = null) : base(instituteId, createdBy)
        {
            Number = number;
            Date = date;
            Description = description;
        }

        private JournalEntry() { }

        public void AddLine(Guid accountId, decimal debit, decimal credit)
        {
            // this Id is JournalEntryId, so we can use it to create the JournalLine,
            // we get it from the base class LedgerBaseEntity
            if (accountId == Guid.Empty)
            {
                throw new ArgumentException("AccountId is required.", nameof(accountId));
            }

            JournalLine journalLine = new JournalLine(Id, InstituteId, CreatedBy, accountId, debit, credit);
            _lines.Add(journalLine);
        }

        public void Post()
        {
            if (_lines.Count == 0)
            {
                throw new InvalidOperationException("Cannot post a journal entry with no lines.");
            }

            if (_lines.Count < 2)
            {
                throw new InvalidOperationException("A journal entry must have at least two lines.");
            }

            decimal totalDebit = _lines.Sum(line => line.Debit);
            decimal totalCredit = _lines.Sum(line => line.Credit);

            if (totalDebit != totalCredit)
            {
                throw new InvalidOperationException("Total debits must equal total credits.");
            }
        }
    }
}
