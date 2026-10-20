using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
    internal class ApplicationUser: IdentityUser<Guid>, IAuditable
    {

        /// <summary>Null = platform-level account (e.g. Developer).</summary>
        public Guid? InstituteId { get; set; }

        // stuffs from our IAdutiable, could not declare it in domain because it would violate the clean arch flow.
        public DateTime CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Guid? DeletedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
