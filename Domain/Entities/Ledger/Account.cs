using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Ledger
{
    public class Account : LedgerBaseEntity
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public AccountType Type { get; private set; }
        public Guid? ParentId { get; private set; }
        public Account? Parent { get; private set; }
        public bool IsPostable { get; private set; }
        public Account(Guid instituteId, Guid? createdBy, string code, string name, AccountType type, Guid? parentId = null, bool isPostable = true) : base(instituteId, createdBy)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Code cannot be empty or null.", nameof(code));
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty or null.", nameof(name));
            }
            if (!IsAccountType(type))
            {
                throw new ArgumentOutOfRangeException(nameof(type), "Invalid Account Type");
            }


            Code = code.Trim();
            Name = name.Trim();
            Type = type;
            ParentId = parentId;
            IsPostable = isPostable;
        }
        private Account() { }

        public bool IsAccountType(AccountType Type)
        {
            if (!Enum.IsDefined(typeof(AccountType), Type))
            {
                return false;
            }

            return true;
        }
    }
}