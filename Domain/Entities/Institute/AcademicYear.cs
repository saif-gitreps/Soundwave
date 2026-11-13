using Domain.Common;

namespace Domain.Entities.Institute
{
    public class AcademicYear : TenantBaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsCurrent { get; set; }

    }
}
