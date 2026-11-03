using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Identity
{
    public class Employee: UserBaseEntity
    {
        public string EmployeeId { get; set; } = string.Empty;
        // this will be unique identifier for the employee,
        // separate from the base user entity's Id
        // just like the rollnumber in a school, this will be unique for each employee
        public EmployeeType Type { get; set; }
        public Guid? DesignationId { get; set; }
        public Guid? DepartmentId { get; set; } 
        public decimal BaseSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal GrossSalary { get; set; }

    }
}
