using Domain.Entities.Ledger;


namespace Domain.Tests.Common
{
    public static class CreateJournalEntry
    {
        public static JournalEntry Create(int number = 1, DateOnly date, String description = "Test Journal Entry")
        {
            Guid instituteId = Guid.NewGuid();
            Guid userId = Guid.NewGuid();

            // Arrange
            return new JournalEntry
            (
                instituteId,
                userId,
                number,
                date: new DateOnly(2026, 11, 14),
                description
            );
        }

    }
}
