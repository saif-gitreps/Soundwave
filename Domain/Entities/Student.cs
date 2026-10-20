using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Student: BaseUserEntity
    {
        public string RollNumber { get; set; } = string.Empty;
        public string ClassId { get; set; } = string.Empty;
        public string? SectionId { get; set; }
        public string AcademicYear { get; set; } = string.Empty;
        public string? GuardianId { get; set; }

    }
}
