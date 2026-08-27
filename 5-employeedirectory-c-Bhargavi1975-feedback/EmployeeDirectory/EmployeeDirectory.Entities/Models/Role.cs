using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.Entities.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string Department { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
    }
}
