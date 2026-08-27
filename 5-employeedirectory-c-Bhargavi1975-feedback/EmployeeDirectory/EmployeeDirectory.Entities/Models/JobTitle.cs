using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.Entities.Models
{
    public class JobTitle
    {
        public int Id { get; set; }
        public required string Title { get; set; }

       
        public int DepartmentId { get; set; }
    }
}
