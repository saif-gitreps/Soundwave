using Domain.Common;
using Domain.Entities.Institute;

namespace Domain.Entities.Identity
{
    public class Student : UserBaseEntity
    {
        public string AdmissionNumber { get; set; } = string.Empty;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<StudentGuardian> StudentGuardians { get; set; } = new List<StudentGuardian>();
    }
}
