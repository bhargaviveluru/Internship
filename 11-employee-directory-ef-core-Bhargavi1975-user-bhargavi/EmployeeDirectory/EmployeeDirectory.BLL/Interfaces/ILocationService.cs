using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.BLL.Interfaces
{
    public interface ILocationService
    {
        void AddLocation(Location location);
        Task<List<Location>> GetLocations();
        Task<bool> LocationExists(string locationName);
        Task<Location?> GetLocationByName(string locationName);



    }
}