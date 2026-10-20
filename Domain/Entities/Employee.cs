using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee: BaseUserEntity
    {
        public Guid EmpId { get; set; }
        public string DesignationId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal GrossSalary { get; set; }
        public string EmployeeRole { get; set; } = string.Empty; // teacher or staff


    }
}
