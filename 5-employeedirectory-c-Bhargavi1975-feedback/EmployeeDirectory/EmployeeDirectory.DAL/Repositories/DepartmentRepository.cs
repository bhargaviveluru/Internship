using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.DAL.Helpers;
using EmployeeDirectory.DAL.Interfaces;

namespace EmployeeDirectory.DAL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly string filePath =Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "departments.json");

        public List<Department> GetDepartments()
        {
            try
            {
                return FileReader.ReadFromFile<Department>(filePath);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public void SaveDepartments(List<Department> departments)
        {
            try
            {
                FileReader.SaveToFile(filePath, departments);
            }
            catch (Exception)
            {
                throw; 
            }
        }
    }
}