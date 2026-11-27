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
                new JournalEntry(Guid.NewGuid(), Guid.NewGuid(), -1, new DateOnly(2026, 11, 13), "Testing with Negative Number"));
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

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => journalEntry.Post());

            Assert.True(journalEntry.IsPosted);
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

        [Fact]
        public void Reverse_Throws_WhenEntryIsNotPosted()
        {
            var journalEntry = Create();
            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversal"));
        }

        [Fact]
        public void Reverse_Shows_LinesWithReversedAmounts()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversal");

            Assert.Equal(journalEntry.Lines.Count, reversedEntry.Lines.Count);
            Assert.Equal(journalEntry.Lines.First().Debit, reversedEntry.Lines.First().Credit);
            Assert.Equal(journalEntry.Lines.First().Credit, reversedEntry.Lines.First().Debit);

            Assert.True(reversedEntry.IsPosted);
        }

        [Fact]
        public void Reverse_SetsReversesEntryId()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversal");

            Assert.Equal(journalEntry.Id, reversedEntry.ReversesEntryId);
        }

        [Fact]
        public void Reverse_DoesNotChangeTheOriginalEntry()
        {
            // the reseverseId is null in the original

            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);
            journalEntry.Post();
            var journalEntryCopy = journalEntry;

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversed");

            Assert.Null(journalEntry.ReversesEntryId);
            Assert.Equal(journalEntryCopy, journalEntry);
        }

        [Fact]
        public void Reverse_Throws_WhenJournalIsStillADraft()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            Assert.Throws<InvalidOperationException>(() => journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversed"));
        }

        [Fact]
        public void Reverse_EqualsReversedDebitAndOriginalCredit()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversal");

            Assert.Equal(reversedEntry.Lines.First().Debit, journalEntry.Lines.First().Credit);
            Assert.Equal(reversedEntry.Lines.First().Credit, journalEntry.Lines.First().Debit);
        }

        [Fact]
        public void ReverseDescription_GetsDefaultTextIfDescriptionNull()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14));
            var actualDescription = "Reversal of journal entry 2 dated 2026-11-14";

            Assert.Equal(reversedEntry.Description, actualDescription);
        }

    }
}
