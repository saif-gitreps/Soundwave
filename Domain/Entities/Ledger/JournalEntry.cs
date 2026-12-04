using Domain.Common;

/*

my notes:

Think of Debit and Credit as two sides of an accounting entry.

They aren't synonyms for increase and decrease.

Their effects depend on the type of account.
Account type	                 Debit	    Credit
Assets (Cash, Bank)	             Increase	Decrease
Expenses (Salary, Electricity)	 Increase	Decrease
Liabilities (Loans, Payables)	 Decrease	Increase
Income (Tuition fees)	         Decrease	Increase
Equity (Owner's capital)	     Decrease	Increase

For now, memorize just this:
- Assets and Expenses increase with Debit.
- Liabilities, Income and Equity increase with Credit.

*/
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

        // this property is used to link a journal entry to its reversal entry, if it has been reversed.
        public Guid? ReversesEntryId { get; private set; }
        public Guid? AccountingPeriodId { get; private set; }
        public AccountingPeriod? AccountingPeriod { get; private set; }

        public JournalEntry(Guid instituteId, Guid? createdBy, int number, DateOnly date, string? description = null, Guid? accountingPeriodId = null) : base(instituteId, createdBy)
        {
            if (number <= 0)
                throw new ArgumentException("Number must be greater than zero.", nameof(number));

            Number = number;
            Date = date;
            Description = description;
            AccountingPeriodId = accountingPeriodId;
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

        public JournalEntry Reverse(Guid? createdBy, int number, DateOnly date, string? description = null)
        {
            // note: "reversed only once" and "not into a closed period" belong in the Application use case, not here.

            if (!IsPosted)
            {
                throw new InvalidOperationException("Only posted journal entries can be reversed.");
            }

            description ??= $"Reversal of journal entry {Number} dated {Date:yyyy-MM-dd}";

            JournalEntry reversedEntry = new JournalEntry(InstituteId, createdBy, number, date, description);

            reversedEntry.ReversesEntryId = Id;

            foreach (JournalLine line in _lines)
            {
                reversedEntry.AddLine(line.AccountId, line.Credit, line.Debit);
            }

            reversedEntry.Post();

            return reversedEntry;
        }
    }
}
