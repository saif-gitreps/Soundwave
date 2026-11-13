using Domain.Entities.Ledger;
using static Domain.Tests.Common.CreateJournalEntry;

namespace Domain.Tests
{
    public class JournalEntryTests
    {
        [Fact]
        public void Constructor_Throws_WhenNumberIsNegative()
        {
            Assert.Throws<ArgumentException>(() =>
                new JournalEntry(Guid.Empty, Guid.NewGuid(), -1, new DateOnly(2026, 11, 13), "Testing with Negative Number"));
        }

        [Fact]
        public void Post_Succeeds_WhenJournalLinesAreReadonly()
        {
            var journalEntry = Create();

            Assert.IsNotType<List<JournalLine>>(journalEntry.Lines);
        }

        [Fact]
        public void Post_Throws_DebitAndCreditDoNotBalance()
        {
            // Arrange
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 400);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => journalEntry.Post());

            // Assert that the journal entry is not posted
            Assert.False(journalEntry.IsPosted);
        }

        [Fact]
        public void Post_Succeeds_When_DebitAndCreditBalance()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            // Act
            journalEntry.Post();

            // Assert
            Assert.True(journalEntry.IsPosted);
        }

        [Fact]
        public void Post_Succeeds_When_DebitAndCreditBalance_WithMultipleLines()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 300, 0);
            journalEntry.AddLine(Guid.NewGuid(), 100, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 400);

            // Act
            journalEntry.Post();

            // Assert
            Assert.True(journalEntry.IsPosted);
        }

        [Fact]
        public void Constructor_Throws_WhenInstituteIdIsEmpty()
        {
            Assert.Throws<ArgumentException>(() =>
                new JournalEntry(Guid.Empty, Guid.NewGuid(), 1, new DateOnly(2026, 11, 13), "Testing without instituteId"));
        }

        [Fact]
        public void Post_Throws_When_AlreadyPosted()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            // Act
            journalEntry.Post();

            // Assert that the journal entry is posted
            Assert.True(journalEntry.IsPosted);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => journalEntry.Post());

            Assert.False(journalEntry.IsPosted);
        }

        [Fact]
        public void Post_Throws_When_LessThanTwoLines()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => journalEntry.Post());

            Assert.False(journalEntry.IsPosted);
        }

        [Fact]
        public void AddLine_Throws_WhenEntryIsPosted()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            // Act
            journalEntry.Post();

            // Assert that the journal entry is posted
            Assert.True(journalEntry.IsPosted);

            Assert.Throws<InvalidOperationException>(() => journalEntry.AddLine(Guid.NewGuid(), 100, 0));
        }
    }
}
