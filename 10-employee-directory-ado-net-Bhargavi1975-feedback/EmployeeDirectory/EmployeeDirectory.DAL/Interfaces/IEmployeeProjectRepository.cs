using EmployeeDirectory.Entities.Models;


namespace EmployeeDirectory.DAL.Interfaces
{
    public interface IEmployeeProjectRepository
    {
        void Add(EmployeeProject employeeProject);
        void Update(EmployeeProject employeeProject);
       bool Delete(string employeeNumber);


    }
}