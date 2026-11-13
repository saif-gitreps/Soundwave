using Domain.Common;

namespace Domain.Entities.Ledger
{
    public class JournalEntry : LedgerBaseEntity
    {
        // this journal entry number is unique within the institute and is used to identify the journal entry
        public int Number { get; private set; }
        public DateOnly Date { get; private set; }
        public string? Description { get; private set; }

        // each journal entry must have at least one debit and one credit line,
        // and the total debits must equal the total credits

        private readonly List<JournalLine> _lines = new List<JournalLine>();

        // to absolutely ensure that the lines are not modifiable.
        public IReadOnlyCollection<JournalLine> Lines => _lines.AsReadOnly();
        public bool IsPosted { get; private set; } = false;

        public JournalEntry(Guid instituteId, Guid? createdBy, int number, DateOnly date, string? description = null) : base(instituteId, createdBy)
        {
            if (number <= 0)
                throw new ArgumentException("Number must be greater than zero.", nameof(number));

            Number = number;
            Date = date;
            Description = description;
        }

        private JournalEntry() { }

        public void AddLine(Guid accountId, decimal debit, decimal credit)
        {
            if (IsPosted)
            {
                throw new InvalidOperationException("Cannot add lines to a posted journal entry.");
            }

            JournalLine journalLine = new JournalLine(Id, InstituteId, CreatedBy, accountId, debit, credit);
            _lines.Add(journalLine);
        }

        public void Post()
        {
            if (IsPosted)
            {
                throw new InvalidOperationException("This journal entry has already been posted.");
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

            IsPosted = true;
        }
    }
}
