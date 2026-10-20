using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    internal class StudentGuardian
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Guid GuardianId { get; set; }
        public Guardian Guardian { get; set; } = null!;
        public GuardianRelationship Relationship { get; set; }
        public bool IsPrimary { get; set; }
    }
}
