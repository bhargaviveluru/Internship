
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.DAL.Repositories;
using EmployeeDirectory.BLL.Interfaces;
using System.Security.Cryptography;
using EmployeeDirectory.Entities.DTOs;
namespace EmployeeDirectory.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeerepo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _employeerepo = repo;
        }

        private string GenerateEmpNoUsingGuid()
        {
            Guid guid = Guid.NewGuid();
            using (var md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(guid.ToByteArray());
                int number = BitConverter.ToUInt16(hashBytes, 0);
                number = number % 10000;
                return $"TZ{number:D4}";
            }
        }

        private string GenerateUniqueEmpNo()
        {
            var employees = _employeerepo.GetAllEmployees();
            string empNo;
            do
            {
                empNo = GenerateEmpNoUsingGuid();
            }
            while (employees.Any(e => e.EmpNo == empNo));
            return empNo;
        }
    
        public void AddEmployee(Employee emp)
        {
            var employees = _employeerepo.GetAllEmployees();

            bool exists = employees.Any(e =>
                e.Email.Equals(emp.Email, StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new Exception("Email already exists.");

            emp.EmpNo = GenerateUniqueEmpNo();

            _employeerepo.AddEmployee(emp);
        }
        public Employee GetEmployeeByEmpNo(string empNo)
        {
            return _employeerepo.GetEmployeeByEmpNo(empNo);
        }

        public List<Employee> GetAllEmployees()
        {
            return _employeerepo.GetAllEmployees();
        }

        public void UpdateEmployee(Employee emp)
        {
            _employeerepo.UpdateEmployee(emp);
        }

        public void DeleteEmployee(string empNo)
        {
            _employeerepo.DeleteEmployee(empNo);
        }

        public List<EmployeeDTO> GetEmployeeList()
        {
            var employees = _employeerepo.GetAllEmployees();
            return employees.Select(emp => new EmployeeDTO
            {
                EmpNo = emp.EmpNo,

                FullName = emp.FullName,

                JobTitle = emp.JobTitle,

                Department = emp.Department,

                Location = emp.Location,

                JoiningDate = emp.JoiningDate,

                Manager = emp.Manager,

                Project = emp.Project
            }).ToList();
        }






    }
}
