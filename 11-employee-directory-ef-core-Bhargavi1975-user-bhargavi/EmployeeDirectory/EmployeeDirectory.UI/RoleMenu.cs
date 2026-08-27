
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
        public async Task show()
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

                        await AddRole();
                        
                        break;

                    case RoleMenuOption.DisplayAllRoles:

                        await DisplayAllRoles();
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
        public async Task AddRole()
        {
            Console.Clear();
            Console.WriteLine("========== ADD ROLE ==========");

  
            Location selectedLocation;

            while (true)
            {
                List<Location> locations = await _locationService.GetLocations();

                Console.WriteLine("Select Location:");

                for (int i = 0; i < locations.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {locations[i].LocationName}");
                }

                Console.WriteLine($"{locations.Count + 1}. Add New Location");

                int locationChoice = ReadChoice(1, locations.Count + 1);

                if (locationChoice == locations.Count + 1)
                {
                    Console.Write("Enter Location Name: ");
                    string locationName = Console.ReadLine()!;

                    if (await _locationService.LocationExists(locationName))
                    {
                        Console.WriteLine("Location already exists.");

                        continue;
                    }

                    Location location = new Location();

                    location.LocationName = locationName;

                    _locationService.AddLocation(location);

                    selectedLocation =await _locationService.GetLocationByName(locationName);
                }
                else
                {
                    selectedLocation = locations[locationChoice - 1];
                }

                break;
            }
            Department selectedDepartment;

            while (true)
            {
                List<Department?> departments =
                    await _locationdepartmentService
                        .GetDepartmentsByLocation(selectedLocation.LocationId);

                Console.WriteLine();

                Console.WriteLine("Select Department:");

                for (int i = 0; i < departments.Count; i++)
                {
                    Console.WriteLine(
                        $"{i + 1}. {departments[i].DepartmentName}");
                }

                Console.WriteLine(
                    $"{departments.Count + 1}. Add New Department");

                int departmentChoice =
                    ReadChoice(1, departments.Count + 1);

                if (departmentChoice == departments.Count + 1)
                {
                    Console.Write("Enter Department Name: ");

                    string departmentName = Console.ReadLine()!;

                    if (await _departmentService.DepartmentExists(
                            selectedLocation.LocationId,
                            departmentName))
                    {
                        Console.WriteLine(
                            "Department already exists in this location.");

                        continue;
                    }

                    Department department = new Department();

                    department.DepartmentName = departmentName;

                    _departmentService.AddDepartment(department);

                    selectedDepartment =
                        await _departmentService.GetDepartmentByName(departmentName)!;
                }
                else
                {
                    selectedDepartment =
                        departments[departmentChoice - 1];
                }

                break;
            }

            bool exist = await _locationdepartmentService.LocationDepartmentExists(selectedLocation.LocationId, selectedDepartment.DepartmentId);
            if (!exist)
            {
                LocationDepartment mapping = new LocationDepartment();
                mapping.LocationId = selectedLocation.LocationId;
                mapping.DepartmentId = selectedDepartment.DepartmentId;
                _locationdepartmentService.AddLocationDepartment(mapping);
            }
            LocationDepartment? locationDepartment = await _locationdepartmentService.GetLocationDepartment(selectedLocation.LocationId, selectedDepartment.DepartmentId);


            while (true)
            {
                string roleName = InputReader.ReadInput("Enter Role Name: ", input => (RoleValidation.ValidateText(input, true, out string err), err));
                if (InputReader.Action == NavigationAction.GoBack)
                    return;
                bool roleexist = await _roleService.RoleExists(roleName, locationDepartment!.LocationDepartmentId);
                if (roleexist)
                {
                    Console.WriteLine("Role already exists.");
                    continue;
                }

                Role role = new Role();

                role.RoleName = roleName;
                role.LocationDepartmentId = locationDepartment.LocationDepartmentId;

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
 
        private async Task DisplayAllRoles()
        {
            try
            {
                var roles = await _roleService.GetRolesDisplay();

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