using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface ILocationRepository
    {
        void Add(Location location);
        Task<List<Location>> GetAll();
        Task<bool> LocationExists(string locationName);
       
        Task<Location?> GetByName(string locationName);
    }
}