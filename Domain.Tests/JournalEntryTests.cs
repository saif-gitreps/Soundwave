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
        public void Reverse_Shows_LinesWithReversedAmounts()
        {
            var journalEntry = Create();

            journalEntry.AddLine(Guid.NewGuid(), 400, 0);
            journalEntry.AddLine(Guid.NewGuid(), 100, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversal");

            for (int i = 0; i < journalEntry.Lines.Count; i++)
            {
                var originalLine = journalEntry.Lines.ElementAt(i);
                var reversedLine = reversedEntry.Lines.ElementAt(i);

                Assert.Equal(originalLine.AccountId, reversedLine.AccountId);
                Assert.Equal(originalLine.Debit, reversedLine.Credit);
                Assert.Equal(originalLine.Credit, reversedLine.Debit);
            }

            Assert.Equal(journalEntry.Lines.Sum(l => l.Credit), reversedEntry.Lines.Sum(l => l.Debit));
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
            Assert.True(reversedEntry.IsPosted);
        }

        // nice thoughts but depreciated
        private JournalEntry Copy(JournalEntry journal)
        {
            var copy = new JournalEntry(journal.InstituteId, journal.CreatedBy, journal.Number, journal.Date, journal.Description);

            foreach (var line in journal.Lines)
            {
                copy.AddLine(line.AccountId, line.Debit, line.Credit);
            }

            return copy;
        }

        // depreciated
        private bool AreBothJournalTheSame(JournalEntry originalJournalAfterReversal, JournalEntry copiedJournal)
        {
            if (originalJournalAfterReversal.Lines.Count != copiedJournal.Lines.Count)
            {
                return false;
            }

            for (int i = 0; i < originalJournalAfterReversal.Lines.Count; i++)
            {
                JournalLine OriginalJournalAfterReversalLine = originalJournalAfterReversal.Lines.ElementAt(i);
                JournalLine CopiedJournalLine = copiedJournal.Lines.ElementAt(i);

                if (OriginalJournalAfterReversalLine.Debit != CopiedJournalLine.Debit ||
                      OriginalJournalAfterReversalLine.Credit != CopiedJournalLine.Credit)
                {
                    return false;
                }
            }

            if (originalJournalAfterReversal.InstituteId != copiedJournal.InstituteId ||
                originalJournalAfterReversal.Number != copiedJournal.Number ||
                originalJournalAfterReversal.CreatedAt != copiedJournal.CreatedAt ||
                originalJournalAfterReversal.CreatedBy != copiedJournal.CreatedBy ||
                originalJournalAfterReversal.Date != copiedJournal.Date ||
                originalJournalAfterReversal.Description != copiedJournal.Description ||
                originalJournalAfterReversal.ReversesEntryId != copiedJournal.ReversesEntryId)
            {
                return false;
            }

            return true;
        }

        [Fact]
        public void Reverse_DoesNotChangeTheOriginalEntry()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);
            journalEntry.Post();

            // snapshot before
            var linesBefore = journalEntry.Lines
                .Select(l => (l.AccountId, l.Debit, l.Credit))
                .ToList();
            var createdAtBefore = journalEntry.CreatedAt;

            journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14), "Reversed");

            // compare after
            var linesAfter = journalEntry.Lines
                .Select(l => (l.AccountId, l.Debit, l.Credit))
                .ToList();

            Assert.Equal(linesBefore, linesAfter);
            Assert.Equal(createdAtBefore, journalEntry.CreatedAt);
            Assert.True(journalEntry.IsPosted);
            Assert.Null(journalEntry.ReversesEntryId);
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
        public void ReverseDescription_GetsDefaultTextIfDescriptionNull()
        {
            var journalEntry = Create();
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            journalEntry.Post();

            var reversedEntry = journalEntry.Reverse(Guid.NewGuid(), 2, new DateOnly(2026, 11, 14));

            Assert.Equal("Reversal of journal entry 1 dated 2026-11-14", reversedEntry.Description);
        }

    }
}
