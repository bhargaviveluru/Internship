using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface ILocationRepository
    {
        void Add(Location location);

        List<Location> GetAll();

        bool LocationExists(string locationName);
        Location? GetByName(string locationName);
    }
}