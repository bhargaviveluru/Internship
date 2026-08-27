using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.Services;
using EmployeeDirectory.BLL.Validations;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.UI.Enums;
using EmployeeDirectory.UI.Reader;
using System.Data;

namespace EmployeeDirectory.UI.Menus
{
    public class RoleMenu
    {
        private readonly IRoleService _roleService;
        private readonly ILocationService _locationService;
        private readonly IDepartmentService _departmentService;
        private readonly IJobTitleService _jobTitleService;

        public RoleMenu(IRoleService roleService,ILocationService locationService,IDepartmentService departmentService,IJobTitleService jobTitleService)
        {
            _roleService = roleService;
            _locationService = locationService;
            _departmentService = departmentService;
            _jobTitleService = jobTitleService;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("Role Menu ");
                Console.WriteLine("1. Add Role");
                Console.WriteLine("2. Display All Roles");
                Console.WriteLine("3. Back");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();
                //int.TryParse(choice, out int option);

                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input. Enter numbers only.");
                    Console.ReadLine();
                    continue;
                }
                switch ((RoleMenuOption)option)
                {
                    case RoleMenuOption.AddRole:

                        AddRole();
                        break;

                    case RoleMenuOption.DisplayAllRoles:

                        DisplayAllRoles();
                        break;

                    case RoleMenuOption.Back:

                        back = true;
                        break;

                    default:

                        Console.WriteLine("Invalid choice");
                        Console.ReadLine();
                        break;
                }

            }
        }
        private void AddRole()
        { 

            var role = new Role();
            List<Location> locations = null;
            //var locations = _locationService.GetLocations();
            try
            {
                locations = _locationService.GetLocations();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading locations.");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nSelect Location:");
            for (int i = 0; i < locations.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {locations[i].Name}");
            }
            Console.WriteLine($"{locations.Count + 1}. Add New Location");
            Console.Write("Enter choice: ");
            int.TryParse(Console.ReadLine(), out int locationChoice);

            if (locationChoice == locations.Count + 1)
            {
                while (true)
                {
                    string newLocation = InputReader.ReadInput("Enter Location: ",input => (RoleValidation.ValidateText(input, true, out string err), err));
                    if (InputReader.Action == NavigationAction.GoBack)
                        continue;
                    bool exists = _roleService.LocationExists(newLocation);

                    if (exists)
                    {
                        Console.WriteLine("Location already exists.");
                        continue;
                    }
                    role.Location = newLocation;

                    break;
                }
            }
            else
            {
                role.Location =locations[locationChoice-1].Name;
            }
            List<Department> departments;

            var selectedLocation = locations
                .FirstOrDefault(l => l.Name.Equals(role.Location, StringComparison.OrdinalIgnoreCase));

            if (selectedLocation == null)
            {
                departments = new List<Department>();
            }
            else
            {

                try
                {
                    departments = _departmentService.GetDepartmentsByLocation(selectedLocation.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error loading departments.");
                    Console.WriteLine(ex.Message);
                    return;
                }


            }
            Console.WriteLine("\nSelect Department:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].Name}");
            }
            Console.WriteLine( $"{departments.Count + 1}. Add New Department");
            Console.Write("Enter choice: ");
            int.TryParse(Console.ReadLine(), out int deptChoice);

            Department selectedDepartment = null;

            if (deptChoice == departments.Count + 1)
            {
                while (true)
                {

                    string newDepartment = InputReader.ReadInput("Enter Department: ",input => (RoleValidation.ValidateText(input, true, out string err), err));
                    if (InputReader.Action == NavigationAction.GoBack)
                        continue;

                    
                    bool exists;
                    if (selectedLocation == null)
                    {

                        exists = false;
                    }
                    else
                    {
                        exists = _roleService.DepartmentExists(selectedLocation.Id, newDepartment);
                    }


                    if (exists)
                    {
                        Console.WriteLine("Department already exists.");
                        continue;
                    }
                    role.Department = newDepartment;
                    break;

                }
            }
            else
            {
              
                selectedDepartment = departments.ElementAtOrDefault(deptChoice - 1);
                if (selectedDepartment == null)
                {
                    Console.WriteLine("Invalid Department Id");
                    return;
                }

                role.Department = selectedDepartment.Name;

            }

            var jobTitles = selectedDepartment != null? _jobTitleService.GetJobsByDepartment(selectedDepartment.Id): new List<JobTitle>();
            Console.WriteLine("\nExisting Roles:");
            if (jobTitles.Count == 0)
            {
                Console.WriteLine("No roles yet.");
            }
            else
            {
                for (int i = 0; i < jobTitles.Count; i++)
                    Console.WriteLine($"{i + 1}. {jobTitles[i].Title}");
            }

            while (true)
            {
                string newRole = InputReader.ReadInput("Enter Role Name: ",input => (RoleValidation.ValidateText(input, true, out string err), err));

                if (InputReader.Action == NavigationAction.GoBack)
                    continue;
                bool exists;
                if (selectedDepartment == null)
                {
                    exists = false;
                }
                else
                {
                    exists = _roleService.JobTitleExists(selectedDepartment.Id, newRole);
                }

                if (exists)
                {
                    Console.WriteLine("Role already exists. Enter a unique role name.");
                    continue;
                }
                role.RoleName = newRole;
                break;
            }

            string description = InputReader.ReadInput(
                 "Enter Description: ",
                 input => (RoleValidation.ValidateText(input, false, out string err), err)
             );

            role.Description = string.IsNullOrWhiteSpace(description) ? "N/A" : description;
            try
            {
                _roleService.AddRole(role);
                Console.WriteLine("Role added successfully!");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add role.");
                Console.WriteLine(ex.Message);
            }

        }

        private void DisplayAllRoles()
        {
            try
            {
                var roles = _roleService.GetAllRoles();
                if (roles.Count == 0)
                {
                    Console.WriteLine("No roles found");
                    Console.ReadLine();
                    return;
                }
                foreach (var role in roles)
                {
                    Console.WriteLine("-------------");
                    Console.WriteLine($"Role Name : {role.RoleName}");
                    Console.WriteLine($"Department: {role.Department}");
                    Console.WriteLine($"Description: {role.Description}");
                    Console.WriteLine($"Location: {role.Location}");
                }

                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unable to display roles");
            
            }
        }


    }
}
