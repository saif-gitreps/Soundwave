using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Institute
{
    public class Section: TenantBaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid AcademicLevelId { get; set; }
        public AcademicLevel AcademicLevel { get; set; } = null!;
        public int? Capacity { get; set; }
    }
}
