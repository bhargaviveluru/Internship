using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        private readonly IEmployeeRoleService _employeeRoleService;
        private readonly IEmployeeProjectService _employeeProjectService;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IEmployeeRoleService employeeRoleService,
            IEmployeeProjectService employeeProjectService)
        {
            _employeeRepository = employeeRepository;
            _employeeRoleService = employeeRoleService;
            _employeeProjectService = employeeProjectService;
        }

        public void AddEmployee(Employee employee)
        {
            if (EmailExists(employee.Email))
            {
                throw new Exception("Email already exists.");
            }

            employee.EmployeeNumber = GenerateEmployeeNumber();

            _employeeRepository.Add(employee);
        }

        public List<Employee> GetEmployees()
        {
            return _employeeRepository.GetAll();
        }

        public Employee GetEmployeeById(string employeeId)
        {
            return _employeeRepository.GetById(employeeId);
        }

    
        public void UpdateEmployee(Employee employee)
        {
            _employeeRepository.Update(employee);
        }
        public bool EmailExists(string email)
        {
            return _employeeRepository.EmailExists(email);
        }
        public string GenerateEmployeeNumber()
        {
            List<Employee> employees = _employeeRepository.GetAll();

            if (!employees.Any())
            {
                return "EMP0001";
            }

            int lastNumber = employees.Max(e =>
                int.Parse(e.EmployeeNumber.Replace("EMP", "")));

            return $"EMP{lastNumber + 1:D4}";
        }
        public EmployeeDetailsDto? GetEmployeeDetailsById(string employeeId)
        {
            return _employeeRepository.GetEmployeeDetailsById(employeeId);
        }

        public void UpdateEmployeeManager(string employeeNumber, string? managerId)
        {
            _employeeRepository.UpdateEmployeeManager(employeeNumber, managerId);
        }
        public bool DeleteEmployee(string employeeNumber)
        {
           bool roleDeleted= _employeeRoleService.DeleteEmployeeRole(employeeNumber);

            bool projectDeleted=  _employeeProjectService.DeleteEmployeeProject(employeeNumber);

            bool employeedeleted= _employeeRepository.DeleteEmployee(employeeNumber);

            return roleDeleted && projectDeleted && employeedeleted;
        }
    }
}
