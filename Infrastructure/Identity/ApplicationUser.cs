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
        
        public string? SystemId { get; set; } // employee id or student id or teacher id or parent id to link to the user login table
        public string? CurrentLoggedInPage { get; set; }


        // here i am implementing the IAuditable interface properties
        public string InstituteId { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
