using Domain.Common;

namespace Domain.Entities.Institute
{
    public class AcademicLevel : TenantBaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public string? Code { get; set; }

    }
}
