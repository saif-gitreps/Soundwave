using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class TenantBaseEntity: BaseEntity, ITenantEntity
    {
        public Guid InstituteId { get; set; }
        // for every Entity that needs a schoolId, we shall let them inherit this, this also grabs all the base stuffs.
        // The reason why we used an abstract class is because we don't want to create a table for this, we just want to inherit it and use it in other entities.
        // We also used an Interface because a class can only inherit from one class but can implement multiple interfaces, Mind you we also need to inherit BaseEntity stuffs.
    }
}
