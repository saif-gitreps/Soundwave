using Domain.Entities.Ledger;


namespace Domain.Tests.Common
{
    public static class CreateJournalEntry
    {
        public static JournalEntry Create(int number = 1, string description = "Test Journal Entry")
        {
            Guid instituteId = Guid.NewGuid();
            Guid userId = Guid.NewGuid();
            DateOnly date = new DateOnly(2026, 11, 14);

            // Arrange
            return new JournalEntry
            (
                instituteId,
                userId,
                number,
                date: date,
                description
            );
        }

    }
}
