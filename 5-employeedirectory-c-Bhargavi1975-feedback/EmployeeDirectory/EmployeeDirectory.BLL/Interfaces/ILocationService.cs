using EmployeeDirectory.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDirectory.BLL.Interfaces
{
    public interface ILocationService
    {
        List<Location> GetLocations();
    }

}
