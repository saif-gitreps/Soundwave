using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AcademicLevel: TenantBaseEntity
    {
        public string Name { get; set; } = String.Empty;
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public string? Code { get; set; }

    }
}
