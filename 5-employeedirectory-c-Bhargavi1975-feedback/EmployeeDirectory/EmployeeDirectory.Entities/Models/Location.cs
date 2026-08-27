using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.Entities.Models
{
    public class Location
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
