using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class JobTitleService : IJobTitleService
    {
        private readonly IJobTitleRepository _jobtitlerepository;
        public JobTitleService(IJobTitleRepository repo)
        {
            _jobtitlerepository = repo;
        }

        public List<JobTitle> GetJobTitles()
        {
            return _jobtitlerepository.GetJobTitles();
        }

        public List<JobTitle> GetJobsByDepartment(int departmentId)
        {
            var jobs = _jobtitlerepository.GetJobTitles();

            return jobs.Where(j => j.DepartmentId == departmentId).ToList();
        }
    }
}

