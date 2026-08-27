using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeRoleRepository
    {
        void Add(EmployeeRole employeeRole);
        EmployeeRole Get(int employeeId);
        void Update(string employeeNumber, int roleId);
        bool Delete(string employeeNumber);
    }
}