using Domain.Common;

namespace Domain.Entities.Identity
{
    public class Guardian : UserBaseEntity
    {
        public string? Occupation { get; set; }

        // We know that a single guardian can have multiple students in the same school.
        public ICollection<StudentGuardian> StudentGuardians { get; set; } = new List<StudentGuardian>();
    }
}
