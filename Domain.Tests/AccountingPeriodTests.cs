using Domain.Entities.Ledger;

namespace Domain.Tests
{
    public class AccountingPeriodTests
    {
        [Fact]
        public void Constructor_Sets_AllTheRequiredProperties()
        {
            DateOnly startDate = new DateOnly(2024, 1, 1);
            DateOnly endDate = new DateOnly(2024, 12, 31);

            // see how i added a lil space, we also cover the trim test case and blank case with this manuever.
            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period ", startDate, endDate);

            Assert.NotNull(accountPeriod);
            Assert.NotEqual(accountPeriod.Name, string.Empty);
            Assert.Equal("Test Period ".Trim(), accountPeriod.Name);
            Assert.Equal(startDate, accountPeriod.StartDate);
            Assert.Equal(endDate, accountPeriod.EndDate);
        }

        [Fact]
        public void Constructor_Throws_WhenNameIsBlank()
        {
            DateOnly startDate = new DateOnly(2024, 1, 1);
            DateOnly endDate = new DateOnly(2024, 12, 31);
            Assert.Throws<ArgumentException>(() =>
                new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), " ", startDate, endDate));
        }

        [Fact]
        public void Constructor_Throws_WhenEndDateIsBeforeStartDate()
        {
            DateOnly startDate = new DateOnly(2024, 12, 1);
            DateOnly endDate = new DateOnly(2024, 1, 1);

            Assert.Throws<ArgumentException>(() =>
                new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", startDate, endDate));
        }

        [Fact]
        public void Constructor_Succeeds_WhenStartDateEqualsEndDate()
        {
            DateOnly date = new DateOnly(2024, 1, 1);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", date, date);

            Assert.NotNull(accountPeriod);
            Assert.Equal(date, accountPeriod.StartDate);
            Assert.Equal(date, accountPeriod.EndDate);
        }

        [Fact]
        public void Close_Sets_IsClosed_And_ClosedBy_And_ClosedAt()
        {
            DateOnly stateDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", stateDate, endDate);

            accountPeriod.Close(Guid.NewGuid());

            Assert.True(accountPeriod.IsClosed);
            Assert.NotNull(accountPeriod.ClosedAt);
            Assert.NotNull(accountPeriod.ClosedBy);
        }

        [Fact]
        public void Close_Throws_When_TriedToCloseMoreThanOnce()
        {
            DateOnly stateDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", stateDate, endDate);

            accountPeriod.Close(Guid.NewGuid());

            Assert.Throws<InvalidOperationException>(() => accountPeriod.Close(Guid.NewGuid()));
        }

        [Fact]
        public void ContainsDate_ReturnsTrue_WhenDateIsWithinPeriod()
        {
            DateOnly stateDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", stateDate, endDate);

            DateOnly dateWithin = new DateOnly(2026, 6, 15);
            DateOnly dateBefore = new DateOnly(2025, 12, 31);
            DateOnly dateAfter = new DateOnly(2027, 1, 1);

            Assert.True(accountPeriod.ContainsDate(dateWithin));
            Assert.True(accountPeriod.ContainsDate(stateDate)); // Date contain is equal to Start date
            Assert.True(accountPeriod.ContainsDate(endDate)); // Date contain is equal to End date
            Assert.False(accountPeriod.ContainsDate(dateBefore));
            Assert.False(accountPeriod.ContainsDate(dateAfter));
        }
    }
}
