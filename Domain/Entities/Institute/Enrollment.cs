using Domain.Common;
using Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Institute.Institute
{
    public class Enrollment: TenantBaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string RollNumber { get; set; } = string.Empty;
        public Guid AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; } = null!;
        public Guid AcademicLevelId { get; set; }
        public AcademicLevel AcademicLevel { get; set; } = null!;
        public Guid? SectionId { get; set; }
        public Section? Section { get; set; }
    }
}
