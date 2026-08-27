
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.DAL.Helpers;
namespace EmployeeDirectory.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.json");
        private List<Employee> _employees;
        public EmployeeRepository()
        {
            _employees = FileReader.ReadFromFile<Employee>(_filePath);
        }
        public List<Employee> GetAllEmployees()
        {
            return _employees;
        }
        public void AddEmployee(Employee emp)
        {
            try
            {
                _employees.Add(emp);
                FileReader.SaveToFile(_filePath, _employees);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Employee GetEmployeeByEmpNo(string empNo)
        {
            return _employees.Find(e => e.EmpNo == empNo);
        }
        public void UpdateEmployee(Employee emp)
        {
            try
            {
                var index = _employees.FindIndex(e => e.EmpNo == emp.EmpNo);
                if (index >= 0)
                {
                    _employees[index] = emp;
                    FileReader.SaveToFile(_filePath, _employees);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void DeleteEmployee(string empNo)
        {
            try
            {
                _employees.RemoveAll(e => e.EmpNo == empNo);
                FileReader.SaveToFile(_filePath, _employees);
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
