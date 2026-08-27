using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.Entities.DTO
{
   public class UpdateEmployeeDto: EmployeeDetailsDto
    {
      
        public int LocationDepartmentId { get; set; }

        public int DepartmentId { get; set; }

        public int RoleId { get; set; }

        public int ProjectId { get; set; }


    }
}
