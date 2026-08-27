using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface ILocationService
    {
        void AddLocation(Location location);

        List<Location> GetLocations();

        bool LocationExists(string locationName);

        Location? GetLocationByName(string locationName);

       
    }
}