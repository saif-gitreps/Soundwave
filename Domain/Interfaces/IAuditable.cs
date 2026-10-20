using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAuditable
    {
        DateTime CreatedAt { get; set; }
        Guid? CreatedBy { get; set; }        // null = system
        DateTime? UpdatedAt { get; set; }
        Guid? UpdatedBy { get; set; }
        DateTime? DeletedAt { get; set; }
        Guid? DeletedBy { get; set; }
        bool IsActive { get; set; }
    }
}
