using Domain.Common;

namespace Domain.Entities.Institute
{
    public class Institute : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string EIIN { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? EstablishedYear { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string CurrencyCode { get; set; } = "BDT";
        public int FinancialYearStartMonth { get; set; } = 1;
    }
}
