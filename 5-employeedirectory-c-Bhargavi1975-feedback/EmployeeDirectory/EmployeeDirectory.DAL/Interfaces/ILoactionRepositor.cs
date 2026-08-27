using System;
using System.Collections.Generic;
using System.Text;
using EmployeeDirectory.Entities.Models;

public interface ILocationRepository
{
    List<Location> GetLocations();
    void SaveLocations(List<Location> locations);

}