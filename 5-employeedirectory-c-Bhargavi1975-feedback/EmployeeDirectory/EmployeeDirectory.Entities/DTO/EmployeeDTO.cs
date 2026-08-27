using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.Entities.DTOs
{
    public class EmployeeDTO
    {
        public string EmpNo { get; set; }

        public string FullName { get; set; }

        public string JobTitle { get; set; }

        public string Department { get; set; }

        public string Location { get; set; }

        public DateTime JoiningDate { get; set; }

        public string Manager { get; set; }

        public string Project { get; set; }
    }
}
