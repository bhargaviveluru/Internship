using AutoMapper;
using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IEmployeeRoleService _employeeRoleService;
        private readonly IEmployeeProjectService _employeeProjectService;

        public EmployeeService(
          IEmployeeRepository employeeRepository,
          IEmployeeRoleService employeeRoleService,
          IMapper mapper,
          IEmployeeProjectService employeeProjectService,
          IUnitOfWork unitOfWork)
        {
            _employeeRepository = employeeRepository;
            _employeeRoleService = employeeRoleService;
            _mapper = mapper;
            _employeeProjectService = employeeProjectService;

            _unitOfWork = unitOfWork;
        }

        public async Task AddEmployee(Employee employee,int roleId,int projectId)
        {
            if (await _unitOfWork.Employees.EmailExists(employee.Email))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            employee.EmployeeNumber = await GenerateEmployeeNumber();

            _unitOfWork.BeginTransaction();

            try
            {
                _unitOfWork.Employees.Add(employee);

                EmployeeRole employeeRole = new EmployeeRole
                {
                    EmployeeNumber = employee.EmployeeNumber,
                    RoleId = roleId
                };

                _unitOfWork.EmployeeRoles.Add(employeeRole);

                EmployeeProject employeeProject = new EmployeeProject
                {
                    EmployeeNumber = employee.EmployeeNumber,
                    ProjectId = projectId
                };

                _unitOfWork.EmployeeProjects.Add(employeeProject);

                _unitOfWork.SaveChanges();

                _unitOfWork.CommitTransaction();
            }
            catch
            {
                _unitOfWork.RollbackTransaction();

                throw;
            }
        }
        public async Task<List<Employee>> GetEmployees()
        {
            return await _employeeRepository.GetAll();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(string employeeId)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new Exception("Employee not found.");
            }

            return employee;
        }


        public async  Task UpdateEmployee(UpdateEmployeeDto employeeDto)
        {
            Employee employee = _mapper.Map<Employee>(employeeDto);

            bool updated = await _employeeRepository.Update(employee);

            if (!updated)
            {
                throw new KeyNotFoundException("Employee not found.");
            }
        }
        public async Task<bool> EmailExists(string email)
        {
            return await _employeeRepository.EmailExists(email);
        }
        public async Task<string> GenerateEmployeeNumber()
        {
            List<Employee> employees = await _employeeRepository.GetAll();

            if (!employees.Any())
            {
                return "EMP0001";
            }

            int lastNumber = employees.Max(e =>
                int.Parse(e.EmployeeNumber.Replace("EMP", "")));

            return $"EMP{lastNumber + 1:D4}";
        }
        private string GetDisplayValue(string? value)
        {
            return value ?? "N/A";
        }
        public async Task<EmployeeDetailsDto> GetEmployeeDetailsById(string employeeId)
        {
            Employee? employee =await _employeeRepository.GetEmployeeDetailsById(employeeId);

            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }

            EmployeeRole? employeeRole =employee.EmployeeRoles.FirstOrDefault();

            EmployeeProject? project =employee.EmployeeProjects.FirstOrDefault();

            return new EmployeeDetailsDto
            {
                EmployeeNumber = employee.EmployeeNumber,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DOB = employee.DOB,
                Email = employee.Email,
                MobileNumber = employee.MobileNumber,
                JoiningDate = employee.JoiningDate,
                ManagerID = employee.ManagerId,

                Location = GetDisplayValue(employeeRole?.Role?.LocationDepartment?.Location?.LocationName),

                Department = GetDisplayValue(employeeRole?.Role?.LocationDepartment?.Department?.DepartmentName),

                Role = GetDisplayValue(employeeRole?.Role?.RoleName),

                Project = GetDisplayValue(project?.Project?.ProjectName)
            };
        }
        public async Task<UpdateEmployeeDto> UpdateEmployeeDetailsById(string employeeId)
        {
            Employee? employee =
                await _employeeRepository.UpdateEmployeeDetailsById(employeeId);

            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }

            EmployeeRole? employeeRole =employee.EmployeeRoles.FirstOrDefault();

            EmployeeProject? project =employee.EmployeeProjects.FirstOrDefault();

            return new UpdateEmployeeDto
            {
                EmployeeNumber = employee.EmployeeNumber,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DOB = employee.DOB,
                Email = employee.Email,
                MobileNumber = employee.MobileNumber,
                JoiningDate = employee.JoiningDate,
                ManagerID = employee.ManagerId,

                Location = GetDisplayValue(employeeRole?.Role?.LocationDepartment?.Location?.LocationName),

                Department = GetDisplayValue(employeeRole?.Role?.LocationDepartment?.Department?.DepartmentName),

                Role = GetDisplayValue(employeeRole?.Role?.RoleName),

                Project = GetDisplayValue(project?.Project?.ProjectName),

                LocationDepartmentId =employeeRole?.Role?.LocationDepartmentId ?? 0,

                DepartmentId =employeeRole?.Role?.LocationDepartment?.DepartmentId ?? 0,

                RoleId =employeeRole?.RoleId ?? 0,

                ProjectId =project?.ProjectId ?? 0
            };
        }


        public async Task UpdateEmployeeManager(string employeeNumber,string? managerId)
        {
            bool updated = await _employeeRepository.UpdateEmployeeManager(employeeNumber, managerId);

            if (!updated)
            {
                throw new KeyNotFoundException("Employee not found.");
            }
        }

        public async Task<bool> DeleteEmployee(string employeeNumber)
        {
            _unitOfWork.BeginTransaction();

            try
            {
                var employeesManaged =await _unitOfWork.Employees.GetEmployeesByManagerId(employeeNumber);

                foreach (var employee in employeesManaged)
                {
                    employee.ManagerId = null;
                }

                bool roleDeleted = await _unitOfWork.EmployeeRoles.Delete(employeeNumber);

                bool projectDeleted =await _unitOfWork.EmployeeProjects.Delete(employeeNumber);

                bool employeeDeleted =await _unitOfWork.Employees.DeleteEmployee(employeeNumber);

                if (roleDeleted || projectDeleted || employeeDeleted)
                {
                    _unitOfWork.RollbackTransaction();
                    return false;
                }

                _unitOfWork.SaveChanges();

                _unitOfWork.CommitTransaction();

                return true;
            }
            catch
            {
                _unitOfWork.RollbackTransaction();
                throw;
            }
        }

    }
}
