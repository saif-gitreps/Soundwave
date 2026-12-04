using static Domain.Tests.Common.CreateJournalEntry;

namespace Domain.Tests
{
    public class JournalLineTests
    {
        [Theory]
        [InlineData(-5, 0)]   // negative debit
        [InlineData(0, -5)]   // negative credit
        [InlineData(5, 5)]    // both nonzero
        [InlineData(0, 0)]    // both zero
        [InlineData(0, 5.002)] // credit with more than 2 decimal places
        [InlineData(5.002, 0)] // debit with more than 2 decimal places
        public void AddLine_Throws_WhenAmountsAreInvalid(decimal debit, decimal credit)
        {
            var journalEntry = Create();

            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.NewGuid(), debit, credit));

            Assert.Empty(journalEntry.Lines);
        }

        /*
        We actually don't need to repeat the same thing, we could just use a theory to avoid repetitive tasks
        
        [Fact]
        public void AddLine_Throws_WhenDebitIsNegative()
        {
            var journalEntry = Create();

            // assert
            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.NewGuid(), -5, 0));

            Assert.Empty(journalEntry.Lines);
        }

        [Fact]
        public void Addline_Throws_WhenCreditIsNegative()
        {
            var journalEntry = Create();

            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.NewGuid(), 0, -5));

            Assert.Empty(journalEntry.Lines);
        }

        [Fact]
        public void AddLine_Throws_WhenBothDebitAndCreditAreGreaterThanZero()
        {
            var journalEntry = Create();

            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.NewGuid(), 5, 5));

            Assert.Empty(journalEntry.Lines);
        }

        [Fact]
        public void AddLine_Throws_WhenBothDebitAndCreditAreZero()
        {
            var journalEntry = Create();

            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.NewGuid(), 0, 0));

            Assert.Empty(journalEntry.Lines);
        }

        [Fact]
        public void AddLine_Succeeds_WhenValidDebitAndCredit()
        {
            var journalEntry = Create();
            // Act
            journalEntry.AddLine(Guid.NewGuid(), 500, 0);
            journalEntry.AddLine(Guid.NewGuid(), 0, 500);

            Assert.Equal(2, journalEntry.Lines.Count);

            Assert.True(journalEntry.IsPosted);
        }
        */

        [Fact]
        public void AddLine_Throws_WhenAccountIdIsEmpty()
        {
            var journalEntry = Create();

            Assert.Throws<ArgumentException>(() => journalEntry.AddLine(Guid.Empty, 500, 0));

            Assert.Empty(journalEntry.Lines);
        }

    }
}
