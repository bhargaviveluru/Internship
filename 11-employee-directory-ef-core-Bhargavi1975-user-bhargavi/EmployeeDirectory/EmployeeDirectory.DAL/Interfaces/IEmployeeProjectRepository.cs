using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeProjectRepository
    {
        void Add(EmployeeProject employeeProject);
        Task Update(EmployeeProject employeeProject);
       Task<bool> Delete(string employeeNumber);

    }
}