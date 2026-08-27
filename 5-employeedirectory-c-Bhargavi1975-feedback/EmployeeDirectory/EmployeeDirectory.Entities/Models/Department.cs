using System;
using System.Collections.Generic;
using System.Text;
namespace EmployeeDirectory.Entities.Models
{
    public class Department
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        
        public int LocationId { get; set; }
    }
}
