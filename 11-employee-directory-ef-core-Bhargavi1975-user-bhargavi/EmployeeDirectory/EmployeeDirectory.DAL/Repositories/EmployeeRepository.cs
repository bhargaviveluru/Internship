using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository

    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
           
        }
        public async Task<bool> EmailExists(string email)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email);
   
        public async Task<List<Employee>> GetAll()
        {
            return await _context.Employees
                .OrderBy(e => e.EmployeeNumber)
                .ToListAsync();
        }
       
        public async Task<Employee?> GetByIdAsync(string employeeId)
        {
            Employee? employee = await _context.Employees.FindAsync(employeeId);

            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            return employee;
        }

        public async Task<bool> Update(Employee employee)
        {
           
            Employee? existingEmployee =await _context.Employees.FindAsync(employee.EmployeeNumber);

            if (existingEmployee == null)
            {
                return false;
            }

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.DOB = employee.DOB;
            existingEmployee.Email = employee.Email;
            existingEmployee.MobileNumber = employee.MobileNumber;
            existingEmployee.JoiningDate = employee.JoiningDate;
            existingEmployee.ManagerId = employee.ManagerId;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateEmployeeManager(string employeeNumber,string? managerId)
        {
            Employee? employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeNumber == employeeNumber);

            if (employee == null)
            {
                return false;
            }

            employee.ManagerId = managerId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Employee?> GetEmployeeDetailsById(string employeeId)
        {
            return await _context.Employees.FindAsync(employeeId);
        }
    
        public async Task<Employee?> UpdateEmployeeDetailsById(string employeeId)
        {
            return await _context.Employees.FindAsync(employeeId);
        }
        public async Task<bool> DeleteEmployee(string employeeNumber)
        {
            Employee? employeeToDelete = await _context.Employees.FindAsync(employeeNumber);

            if (employeeToDelete == null)
            {
                return false;
            }

            _context.Employees.Remove(employeeToDelete);
    
            return true;
        }
        public async Task<List<Employee>> GetEmployeesByManagerId(string managerId)
        {
            return await _context.Employees
        .Where(e => e.ManagerId == managerId)
        .ToListAsync();
        }




    }
}








