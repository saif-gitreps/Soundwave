using Domain.Entities.Ledger;

namespace Domain.Tests
{
    public class AccountTests
    {
        [Theory]
        [InlineData(" ")]
        [InlineData("")]
        public void Constructor_Throws_WhenAccountCodeIsBlank(string code)
        {
            Assert.Throws<ArgumentException>(() => new Account(
                Guid.NewGuid(), Guid.NewGuid(), code, "Test Account", Enums.AccountType.Asset, null, true));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_Throws_WhenNameIsBlank(string name)
        {
            Assert.Throws<ArgumentException>(() => new Account(
                Guid.NewGuid(), Guid.NewGuid(), "A101", name, Enums.AccountType.Asset, null, true));
        }

        [Fact]
        public void Constructor_Throws_WhenAccountTypeIsInvalid()
        {
            Assert.Throws<ArgumentException>(() => new Account(
                Guid.NewGuid(), Guid.NewGuid(), "A101", "Test Account", (Enums.AccountType)999, null, true));
        }

        [Fact]
        public void Constructor_Throws_WhenParentIdIsSameAsAccountId()
        {
            var accountId = Guid.NewGuid();
            Assert.Throws<ArgumentException>(() => new Account(
                accountId, Guid.NewGuid(), "A101", "Test Account", Enums.AccountType.Asset, accountId, true));
        }

        [Fact]
        public void Constructor_TrimsCode()
        {
            var account = new Account(
                Guid.NewGuid(), Guid.NewGuid(), "  A101  ", "Test Account", Enums.AccountType.Asset, null, true);

            Assert.Equal("A101", account.Code);
        }

        [Fact]
        public void Constructor_TrimsName()
        {
            var account = new Account(
                Guid.NewGuid(), Guid.NewGuid(), "A101", "  Test Account  ", Enums.AccountType.Asset, null, true);

            Assert.Equal("Test Account", account.Name);
        }

        [Fact]
        public void Constructor_DefaultsToPostable()
        {
            var account = new Account(
                Guid.NewGuid(), Guid.NewGuid(), "A101", "  Test Account  ", Enums.AccountType.Asset, null, true);

            Assert.True(account.IsPostable);
        }

        [Fact]
        public void Constructor_Succeeds_WithValidParameters()
        {
            var account = new Account(
                Guid.NewGuid(), Guid.NewGuid(), "A101", "Cash Account", Enums.AccountType.Asset, null, true);
            Assert.Equal("A101", account.Code);
            Assert.Equal("Cash Account", account.Name);
            Assert.Equal(Enums.AccountType.Asset, account.Type);
            Assert.Null(account.ParentId);
            Assert.True(account.IsPostable);
        }

    }
}
