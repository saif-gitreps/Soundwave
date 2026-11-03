using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Identity
{
    public class Guardian: UserBaseEntity
    {
        public string? Occupation { get; set; }

        // We know that a single guardian can have multiple students in the same school.
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
