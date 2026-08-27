
using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Entities.DTOs;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.UI.Enums;
using EmployeeDirectory.UI.Reader;
using EmployeeDirectory.UI.Validations;
using ConsoleTables;
namespace EmployeeDirectory.UI
{
    class RolesMenu
    {
        private ILocationService _locationService;
        private ILocationDepartmentService _locationdepartmentService;
        private IDepartmentService _departmentService;
        private IRoleService _roleService;
        public RolesMenu(ILocationService locationServices, ILocationDepartmentService locationdepartmentService, IDepartmentService departmentService, IRoleService roleService)
        {
            _locationService = locationServices;
            _locationdepartmentService = locationdepartmentService;
            _departmentService = departmentService;
            _roleService = roleService;
        }
        public void show()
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
                string choice = Console.ReadLine()!;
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
        public void AddRole()
        {
            Console.Clear();
            Console.WriteLine("========== ADD ROLE ==========");
            List<Location> locations = _locationService.GetLocations();
            Console.WriteLine("Select Location:");
            for (int i = 0; i < locations.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {locations[i].LocationName}");
            }

            Console.WriteLine($"{locations.Count + 1}. Add New Location");
            int locationChoice = ReadChoice(1, locations.Count + 1);
            Location selectedLocation;
            if (locationChoice == locations.Count + 1)
            {
                Console.Write("Enter Location Name : ");
                string locationName = Console.ReadLine()!;
                if (_locationService.LocationExists(locationName))
                {
                    Console.WriteLine("Location already exists.");
                    return;
                }
                Location location = new Location();
                location.LocationName = locationName;
                _locationService.AddLocation(location);
                selectedLocation = _locationService.GetLocationByName(locationName)!;
            }
            else
            {
                selectedLocation = locations[locationChoice - 1];
            }
            List<Department> departments = _locationdepartmentService.GetDepartmentsByLocation(selectedLocation.LocationID);
            Console.WriteLine();
            Console.WriteLine("Select Department:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
            }
            Console.WriteLine($"{departments.Count + 1}. Add New Department");
            int departmentChoice = ReadChoice(1, departments.Count + 1);
            Department selectedDepartment;
            if (departmentChoice == departments.Count + 1)
            {
                Console.Write("Enter Department Name : ");
                string departmentName = Console.ReadLine()!;
                if (_departmentService.DepartmentExists(selectedLocation.LocationID, departmentName))
                {
                    Console.WriteLine("Department already exists in this location.");
                    return;
                }
                Department department = new Department();
                department.DepartmentName = departmentName;
                _departmentService.AddDepartment(department);
                selectedDepartment = _departmentService.GetDepartmentByName(departmentName)!;
            }
            else
            {
                selectedDepartment = departments[departmentChoice - 1];
            }
            if (!_locationdepartmentService.LocationDepartmentExists(selectedLocation.LocationID, selectedDepartment.DepartmentID))
            {
                LocationDepartment mapping = new LocationDepartment();
                mapping.LocationID = selectedLocation.LocationID;
                mapping.DepartmentID = selectedDepartment.DepartmentID;
                _locationdepartmentService.AddLocationDepartment(mapping);
            }
            LocationDepartment? locationDepartment = _locationdepartmentService.GetLocationDepartment(selectedLocation.LocationID, selectedDepartment.DepartmentID);


            while (true)
            {
                string roleName = InputReader.ReadInput("Enter Role Name: ", input => (RoleValidation.ValidateText(input, true, out string err), err));
                if (InputReader.Action == NavigationAction.GoBack)
                    return;

                if (_roleService.RoleExists(roleName, locationDepartment!.LocationDepartmentID))
                {
                    Console.WriteLine("Role already exists.");
                    continue;
                }

                Role role = new Role();

                role.RoleName = roleName;
                role.LocationDepartmentID = locationDepartment.LocationDepartmentID;

                _roleService.AddRole(role);

                Console.WriteLine();
                Console.WriteLine("Role added successfully.");
                Console.ReadKey();
                break;


            }
        }

        private int ReadChoice(int min, int max)
        {
            while (true)
            {
                Console.Write("Enter Choice : ");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if (choice >= min && choice <= max)
                    {
                        return choice;
                    }
                }
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
 
        private void DisplayAllRoles()
        {
            try
            {
                var roles = _roleService.GetRolesDisplay();

                if (roles.Count == 0)
                {
                    Console.WriteLine("No roles found.");
                    return;
                }

                ConsoleTable table = new ConsoleTable(
                    "Location",
                    "Department",
                    "Role"
                );

                foreach (RoleDisplayDto role in roles)
                {
                    table.AddRow(
                        role.LocationName,
                        role.DepartmentName,
                        role.RoleName
                    );
                }

                table.Write();
            }
            catch (Exception)
            {
                Console.WriteLine("Unable to display roles.");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

    }


}