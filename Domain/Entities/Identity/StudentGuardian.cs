using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Identity
{
    public class StudentGuardian : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Guid GuardianId { get; set; }
        public Guardian Guardian { get; set; } = null!;
        public GuardianRelationship Relationship { get; set; }
        public bool IsPrimary { get; set; }
    }
}
