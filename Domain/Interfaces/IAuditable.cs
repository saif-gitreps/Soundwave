using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAuditable
    {
        string InstituteId { get; set; }
        DateTime CreatedAt { get; set; }
        string CreatedBy { get; set; }
        DateTime? UpdatedAt { get; set; }
        string? UpdatedBy { get; set; }
        DateTime? DeletedAt { get; set; }
        string? DeletedBy { get; set; }
        bool IsActive { get; set; }
    }
}
