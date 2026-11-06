using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Ledger
{
    public class Account : LedgerBaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public Guid? ParentId { get; set; }
        public Account? Parent { get; set; }
        public bool IsPostable { get; set; }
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

            Code = code;
            Name = name;
            Type = type;
            ParentId = parentId;
            IsPostable = isPostable;
        }
        private Account() { }
    }
}