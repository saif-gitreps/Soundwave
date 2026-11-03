using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Identity
{
    public class User: BaseEntity
    {
        // this User will remain empty because we will use IdentityUser from Microsoft.AspNetCore.Identity for user management
        // now that violates clean architecture principles, the actual user will be in the Infrastructure layer, which will
        // inherit the IAuditable interface from the Domain layer, and will be used in the Application layer for user management.
        // this is just a note to remind myself that the User entity in the Domain layer is not used for user management, but rather for auditing purposes.
    }
}
