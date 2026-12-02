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

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period ", startDate, endDate);

            Assert.Equal("Test Period", accountPeriod.Name);
            Assert.Equal(startDate, accountPeriod.StartDate);
            Assert.Equal(endDate, accountPeriod.EndDate);
            Assert.False(accountPeriod.IsClosed);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_Throws_WhenNameIsBlank(string name)
        {
            DateOnly startDate = new DateOnly(2024, 1, 1);
            DateOnly endDate = new DateOnly(2024, 12, 31);
            Assert.Throws<ArgumentException>(() =>
                new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), name, startDate, endDate));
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

            Assert.Equal(date, accountPeriod.StartDate);
            Assert.Equal(date, accountPeriod.EndDate);
        }

        [Fact]
        public void Close_Sets_IsClosed_And_ClosedBy_And_ClosedAt()
        {
            DateOnly startDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", startDate, endDate);

            var closer = Guid.NewGuid();
            accountPeriod.Close(closer);
            Assert.Equal(closer, accountPeriod.ClosedBy);

            Assert.True(accountPeriod.IsClosed);
            Assert.NotNull(accountPeriod.ClosedAt);
        }

        [Fact]
        public void Close_Throws_When_TriedToCloseMoreThanOnce()
        {
            DateOnly startDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", startDate, endDate);

            var closer = Guid.NewGuid();
            accountPeriod.Close(closer);

            Assert.Throws<InvalidOperationException>(() => accountPeriod.Close(Guid.NewGuid()));
            Assert.Equal(closer, accountPeriod.ClosedBy);
        }

        [Theory]
        [InlineData(2026, 1, 1)]    // start date
        [InlineData(2026, 6, 15)]   // somewhere in between
        [InlineData(2026, 12, 31)]  // end date
        public void ContainsDate_ReturnsTrue_WhenDateIsInsidePeriod(int year, int month, int day)
        {
            DateOnly startDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", startDate, endDate);

            Assert.True(accountPeriod.ContainsDate(new DateOnly(year, month, day)));
        }

        [Theory]
        [InlineData(2025, 12, 30)]    // date before start date
        [InlineData(2027, 1, 1)]  // date after end date
        public void ContainsDate_ReturnsFalse_WhenDateIsOutsidePeriod(int year, int month, int day)
        {
            DateOnly startDate = new DateOnly(2026, 1, 1);
            DateOnly endDate = new DateOnly(2026, 12, 31);

            AccountingPeriod accountPeriod = new AccountingPeriod(Guid.NewGuid(), Guid.NewGuid(), "Test Period", startDate, endDate);

            Assert.False(accountPeriod.ContainsDate(new DateOnly(year, month, day)));
        }
    }
}
