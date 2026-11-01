using Domain.Common;

namespace Domain.Entities
{
    public class JournalEntry : LedgerBaseEntity
    {
        public int Number { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public List<JournalLine> Lines { get; set; } = new List<JournalLine>();
    }
}
