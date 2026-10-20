using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class BaseUserEntity: TenantBaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string CurrentAddress { get; set; } = string.Empty;
        public string? PermanentAddress { get; set; } // in our UI we will set a checkbox which sets curr add as perm address.
        public string Nationality { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public BloodGroup? BloodGroup { get; set; }
        public string? Religion { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhoneNumber { get; set; }
        public string? CardId { get; set; }
        public string? BiometricId { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? NID { get; set; }
        public string? PassportNumber { get; set; }
        public Guid? UserId { get; set; } // to link to the user login table (foreign key)
    }
}
