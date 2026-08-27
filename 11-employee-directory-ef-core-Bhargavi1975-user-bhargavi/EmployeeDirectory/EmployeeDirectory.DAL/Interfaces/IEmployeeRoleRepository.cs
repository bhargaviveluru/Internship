using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeRoleRepository
    {
        void Add(EmployeeRole employeeRole);
   
        Task<EmployeeRole?> Get(string employeeNumber);
        Task<bool> Update(string employeeNumber, int roleId);
        Task<bool> Delete(string employeeNumber);
    }
}