using Domain.Common;

namespace Domain.Entities.Ledger
{
    public class JournalEntry : LedgerBaseEntity
    {
        public int Number { get; set; }
        public DateOnly Date { get; set; }
        public string? Description { get; set; }
        private readonly List<JournalLine> _lines = new List<JournalLine>();
        public IReadOnlyCollection<JournalLine> Lines => _lines;
    }
}
