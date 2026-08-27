using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.DAL.Interfaces;
using EmployeeDirectory.Entities.Models;
namespace EmployeeDirectory.BLL.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _rolerepository;
        private readonly ILocationRepository _locationRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IJobTitleRepository _jobRepository;
        public RoleService(IRoleRepository repo,ILocationRepository locationRepo,IDepartmentRepository departmentRepo,IJobTitleRepository jobRepo)
        {
            _rolerepository = repo;
            _locationRepository = locationRepo;
            _departmentRepository = departmentRepo;
            _jobRepository = jobRepo;
        }
        public void AddRole(Role role)
        {
            _rolerepository.AddRole(role);
            SyncToEmployeeData(role);
        }
        public List<Role> GetAllRoles()
        {
            return _rolerepository.GetAllRoles();
        }
        public List<Role> GetRolesByDepartment(string location, string department)
        {
            var roles = _rolerepository.GetAllRoles();
            return roles.Where(r => r.Location.Equals(location, StringComparison.OrdinalIgnoreCase) && r.Department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        private void SyncToEmployeeData(Role role)
        {
            var locations = _locationRepository.GetLocations();
            var departments = _departmentRepository.GetDepartments();
            var jobTitles = _jobRepository.GetJobTitles();
            var location = locations.FirstOrDefault(l => l.Name.Equals(role.Location, StringComparison.OrdinalIgnoreCase));
            if (location == null)
            {
                int newLocationId = locations.Any() ? locations.Max(l => l.Id) + 1 : 1;
                location = new Location
                {
                    Id = newLocationId,
                    Name = role.Location
                };

                locations.Add(location);
                _locationRepository.SaveLocations(locations);
            }

            var department = departments.FirstOrDefault(d => d.Name.Equals(role.Department, StringComparison.OrdinalIgnoreCase) && d.LocationId == location.Id);
            if (department == null)
            {
                int newDeptId = departments.Any() ? departments.Max(d => d.Id) + 1 : 1;
                department = new Department
                {
                    Id = newDeptId,
                    Name = role.Department,
                    LocationId = location.Id
                };

                departments.Add(department);
                _departmentRepository.SaveDepartments(departments);
            }
            var job = jobTitles.FirstOrDefault(j => j.Title.Equals(role.RoleName, StringComparison.OrdinalIgnoreCase) && j.DepartmentId == department.Id);
            if (job == null)
            {
                int newJobId = jobTitles.Any() ? jobTitles.Max(j => j.Id) + 1 : 1;
                jobTitles.Add(new JobTitle
                {
                    Id = newJobId,
                    Title = role.RoleName,
                    DepartmentId = department.Id
                });

                _jobRepository.SaveJobTitles(jobTitles);


            }
        }
        public bool LocationExists(string location)
        {
            var locations = _locationRepository.GetLocations();
            return locations.Any(l =>l.Name.Equals(location, StringComparison.OrdinalIgnoreCase));
        }

        public bool DepartmentExists(int locationId, string department)
        {
            var departments = _departmentRepository.GetDepartments();
            return departments.Any(d =>d.LocationId == locationId &&d.Name.Equals(department, StringComparison.OrdinalIgnoreCase));
        }

        public bool JobTitleExists(int departmentId, string roleName)
        {
            var jobs = _jobRepository.GetJobTitles();
            return jobs.Any(j =>j.DepartmentId == departmentId &&j.Title.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        }














































    }
}
