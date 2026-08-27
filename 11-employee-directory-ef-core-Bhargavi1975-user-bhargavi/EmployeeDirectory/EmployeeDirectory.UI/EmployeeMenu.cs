using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.UI.Enums;
using EmployeeDirectory.UI.Reader;
using EmployeeDirectory.UI.Validations;
using ConsoleTables;
namespace EmployeeDirectory.UI.Menu
{
    public class EmployeeMenu
    {
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeRoleService _employeeRoleService;
        private readonly IEmployeeProjectService _employeeProjectService;
        private readonly ILocationService _locationService;
        private readonly ILocationDepartmentService _locationDepartmentService;
        private readonly IRoleService _roleService;
        private readonly IProjectService _projectService;

        public EmployeeMenu(
           IEmployeeService employeeService,
            IEmployeeRoleService employeeRoleService,
            IEmployeeProjectService employeeProjectService,
            ILocationService locationService,
            ILocationDepartmentService locationDepartmentService,
            IRoleService roleService,
            IProjectService projectService)
        {
            _employeeService = employeeService;
            _employeeRoleService = employeeRoleService;
            _employeeProjectService = employeeProjectService;
            _locationService = locationService;
            _locationDepartmentService = locationDepartmentService;
            _roleService = roleService;
            _projectService = projectService;
        }

        public async Task Run()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("Employee Menu ");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Display by EmployeeNumber");
                Console.WriteLine("3. Display All");
                Console.WriteLine("4. Edit Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Back to Main Menu");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine()!.Trim();
                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.ReadLine();
                    return;
                }
                switch ((EmployeeMenuOption)option)
                {
                    case EmployeeMenuOption.AddEmployee:

                        await AddEmployee();
                        break;

                    case EmployeeMenuOption.DisplayOne:

                        await DisplayEmployeeByEmpNo();
                        break;

                    case EmployeeMenuOption.DisplayAll:

                         await DisplayEmployees();
                        break;

                    case EmployeeMenuOption.EditEmployee:

                        await EditEmployee();
                        break;

                    case EmployeeMenuOption.DeleteEmployee:

                        await DeleteEmployee();
                        break;

                    case EmployeeMenuOption.BackToMainMenu:

                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private async Task AddEmployee()
        {
            
            int currentLocationId = 0;
            int currentDepartmentId = 0;
            int currentRoleId = 0;
            int currentProjectId = 0;

            Console.WriteLine("Choose below options if need!");
            Console.WriteLine("1. # => Press # for Go Back");
            Console.WriteLine("2. $ => Press $ for Exit Form");

            Employee employee = new Employee();

            employee.EmployeeNumber = await _employeeService.GenerateEmployeeNumber();
            int currentStep = 1;
            while (true)
            {
                switch (currentStep)
                {
                    case 1:
                        employee.FirstName = InputReader.ReadInput(
                            "Enter First Name *: ",
                            input => (EmployeeValidation.ValidateName(input, out string err), err));

                        if (InputReader.Action == NavigationAction.Exit)
                        {
                            var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");
                            if (confirmExit == ConfirmOption.Yes)
                                return;
                            continue;
                        }
                        if (InputReader.Action == NavigationAction.GoBack)
                        {
                            Console.WriteLine("Already at first step.");
                            continue;
                        }
                        currentStep++;
                        break;


                    case 2:
                        employee.LastName = InputReader.ReadInput(
                            "Enter Last Name *: ",
                            input => (EmployeeValidation.ValidateName(input, out string err), err));

                        if (InputReader.Action == NavigationAction.Exit)
                        {
                            var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");
                            if (confirmExit == ConfirmOption.Yes)
                                return;

                            continue;
                        }
                        if (InputReader.Action == NavigationAction.GoBack)
                        {
                            currentStep--;
                            continue;
                        }
                        currentStep++;
                        break;




                    case 3:
                        employee.Email = InputReader.ReadInput(
                            "Enter Email *: ",
                            input => (EmployeeValidation.ValidateEmail(input, out string err), err));

                        if (InputReader.Action == NavigationAction.Exit)
                        {
                            var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");
                            if (confirmExit == ConfirmOption.Yes)
                                return;

                            continue;
                        }
                        if (InputReader.Action == NavigationAction.GoBack)
                        {
                            currentStep--;
                            continue;
                        }
                        currentStep++;
                        break;


                    case 4:
                        string mobile = InputReader.ReadInput(
                            "Enter Mobile: ",
                            input => (EmployeeValidation.ValidateMobile(input, out string err), err));
                        employee.MobileNumber = string.IsNullOrWhiteSpace(mobile) ? "N/A" : mobile;
                        if (InputReader.Action == NavigationAction.Exit)
                        {
                            var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");
                            if (confirmExit == ConfirmOption.Yes)
                                return;
                            continue;
                        }
                        if (InputReader.Action == NavigationAction.GoBack)
                        {
                            currentStep--;
                            continue;
                        }
                        currentStep++;
                        break;

                    case 5:

                        List<Location> locations = await _locationService.GetLocations();

                        Console.WriteLine("\nSelect Location:");

                        int locationIndex = InputReader.SelectFromList(locations, location => location.LocationName);

                        if (locationIndex == -1)
                            return;

                        if (locationIndex == -2)
                        {
                            currentStep--;
                            break;
                        }

                        Location selectedLocation = locations[locationIndex];
                        currentLocationId = selectedLocation.LocationId;
                        currentStep++;
                        break;


                    case 6:

                        List<Department?> departments =await _locationDepartmentService.GetDepartmentsByLocation(currentLocationId);

                        Console.WriteLine("\nSelect Department:");

                        int departmentIndex = InputReader.SelectFromList(
                            departments,
                            department => department.DepartmentName);

                        if (departmentIndex == -1)
                            return;

                        if (departmentIndex == -2)
                        {
                            currentStep--;
                            break;
                        }

                        Department? selectedDepartment = departments[departmentIndex];

                        currentDepartmentId = selectedDepartment.DepartmentId;

                        currentStep++;
                        break;



                    case 7:

                        LocationDepartment? locationDepartment = await _locationDepartmentService.GetLocationDepartment(currentLocationId, currentDepartmentId);

                        if (locationDepartment == null)
                        {
                            Console.WriteLine("No roles found for the selected Location and Department.");
                            Console.ReadKey();
                            currentStep--;
                            break;
                        }

                        List<Role> allRoles = await _roleService.GetRoles();

                        List<Role> availableRoles = allRoles
                            .Where(role => role.LocationDepartmentId == locationDepartment.LocationDepartmentId)
                            .ToList();

                        if (availableRoles.Count == 0)
                        {
                            Console.WriteLine("No roles found.");
                            Console.ReadKey();
                            currentStep--;
                            break;
                        }

                        Console.WriteLine("\nSelect Role:");

                        int roleIndex = InputReader.SelectFromList(availableRoles, role => role.RoleName);

                        if (roleIndex == -1)
                            return;

                        if (roleIndex == -2)
                        {
                            currentStep--;
                            break;
                        }

                        Role selectedRole = availableRoles[roleIndex];

                        currentRoleId = selectedRole.RoleId;

                        currentStep++;
                        break;


                    case 8:

                        List<Employee> managers = await _employeeService.GetEmployees();


                        if (managers.Count == 0)
                        {
                            employee.ManagerId = null;
                            currentStep++;
                            break;
                        }

                        Console.WriteLine("\nSelect Manager:");

                        int managerIndex = InputReader.SelectFromList(
                            managers,
                            manager => $"{manager.EmployeeNumber} - {manager.FirstName} {manager.LastName}");

                        if (managerIndex == -1)
                            return;

                        if (managerIndex == -2)
                        {
                            currentStep--;
                            break;
                        }

                        employee.ManagerId = managers[managerIndex].EmployeeNumber;

                        currentStep++;
                        break;



                    case 9:

                        List<Project> projects = await _projectService.GetProjects();
                        List<string> projectList = projects.Select(project => project.ProjectName).ToList();
                        projectList.Add("Add New Project");

                        Console.WriteLine("\nSelect Project:");

                        int projectIndex = InputReader.SelectFromList(
                            projectList,
                            project => project);

                        if (projectIndex == -1)
                            return;

                        if (projectIndex == -2)
                        {
                            currentStep--;
                            break;
                        }

                        if (projectIndex == projectList.Count - 1)
                        {
                            string projectName = InputReader.ReadInput("Enter Project Name: ", input =>
                            {
                                if (string.IsNullOrWhiteSpace(input))
                                    return (false, "Project Name is required.");

                                if (_projectService.ProjectExists(input))

                                    return (false, "Project already exists.");

                                bool isValid = EmployeeValidation.ValidateProject(input, out string errorMessage);
                                return (isValid, errorMessage);
                            });




                            if (InputReader.Action == NavigationAction.Exit)
                            {
                                var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");

                                if (confirmExit == ConfirmOption.Yes)
                                    return;

                                continue;
                            }

                            if (InputReader.Action == NavigationAction.GoBack)
                            {
                                continue;
                            }

                            Project project = new Project
                            {
                                ProjectName = projectName
                            };

                            _projectService.AddProject(project);

                            Project? addedProject = await _projectService.GetProjectByName(projectName);

                            currentProjectId = addedProject!.ProjectId;
                        }
                        else
                        {
                            currentProjectId = projects[projectIndex].ProjectId;
                        }

                        currentStep++;
                        break;
                    case 10:

                        employee.DOB = InputReader.ReadDateInput(
                            "Enter Date Of Birth (yyyy-MM-dd): ",
                            input =>
                            {
                                bool isValid = EmployeeValidation.ValidateDate(input, out DateOnly date);
                                return (isValid, date);
                            });

                        if (InputReader.Action == NavigationAction.Exit)
                        {
                            var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");

                            if (confirmExit == ConfirmOption.Yes)
                                return;

                            continue;
                        }

                        if (InputReader.Action == NavigationAction.GoBack)
                        {
                            currentStep--;
                            continue;
                        }


                        currentStep++;
                        break;

                    case 11:

                        while (true)
                        {
                            try
                            {
                                employee.JoiningDate = InputReader.ReadDateInput(
                                    "Enter Joining Date (yyyy-MM-dd): ",
                                    input =>
                                    {
                                        bool isValid = EmployeeValidation.ValidateDate(input, out DateOnly date);
                                        return (isValid, date);
                                    });

                                if (InputReader.Action == NavigationAction.Exit)
                                {
                                    var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");

                                    if (confirmExit == ConfirmOption.Yes)
                                        return;

                                    continue;
                                }

                                if (InputReader.Action == NavigationAction.GoBack)
                                {
                                    currentStep--;
                                    break;
                                }


                                EmployeeValidation.ValidateJoiningDate(employee.DOB, employee.JoiningDate);

                                currentStep++;
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        break;
                    case 12:

                        Console.WriteLine("\nCONFIRM TO SAVE FORM");
                        Console.WriteLine("1. Save Employee");
                        Console.WriteLine("2. Cancel");

                        Console.Write("Enter Choice: ");
                        string? saveChoice = Console.ReadLine();

                        if (saveChoice == "1")
                        {
                            var confirmSave =
                                InputReader.ConfirmAction(
                                    "Are you sure you want to save employee?");

                            if (confirmSave == ConfirmOption.Yes)
                            {
                                try
                                {
                                    await _employeeService.AddEmployee(employee,currentRoleId,currentProjectId);

                                    Console.WriteLine("\nEmployee Added Successfully.");
                                }
                               
                                catch (InvalidOperationException ex)
                                {
                                   

                                    Console.WriteLine(ex.Message);
                                }
                                catch (KeyNotFoundException ex)
                                {


                                    Console.WriteLine(ex.Message);
                                }

                                Console.ReadKey();

                                return;
                            }

                            continue;
                        }
                        else if (saveChoice == "2")
                        {
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");

                            continue;
                        }

                }
            }
        }

        private async Task DisplayEmployees()
        {
            try
            {
                Console.Clear();

                List<Employee> employees = await _employeeService.GetEmployees();

                if (employees.Count == 0)
                {
                    Console.WriteLine("No employees found.");
                    Console.ReadKey();
                    return;
                }
                Console.WriteLine("== Employee List =====");

                ConsoleTable table = new ConsoleTable(
                         "EmployeeNumber",
                         "Name",
                         "DOB",
                         "Email",
                         "Mobile",
                         "Joining Date",
                         "Manager"
             );
                table.Configure(options => options.EnableCount = false);

                foreach (Employee employee in employees)
                {
                    table.AddRow(
                        employee.EmployeeNumber,
                        $"{employee.FirstName} {employee.LastName}",
                        employee.DOB.ToString("yyyy-MM-dd"),
                        employee.Email,
                        employee.MobileNumber,
                        employee.JoiningDate.ToString("yyyy-MM-dd"),
                        employee.ManagerId
                    );
                }

                table.Write();


                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }




        private async Task<EmployeeDetailsDto?> SelectEmployeeForDisplay()
        {
            List<Employee> employees = await _employeeService.GetEmployees();

            if (employees == null || employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                Console.ReadKey();
                return null;
            }


            Console.Clear();

            Console.WriteLine("Emp No\t\tFull Name");
            Console.WriteLine("----------------------------------------");

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.EmployeeNumber}\t\t{emp.FirstName} {emp.LastName}");
            }

            Console.Write("\nEnter Employee Number or press 0 to go back: ");
            string? employeeNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(employeeNumber))
            {
                Console.WriteLine("Employee number is required.");
                return null;
            }


            if (employeeNumber == "0")
                return null;

            EmployeeDetailsDto? selectedEmployee = await _employeeService.GetEmployeeDetailsById(employeeNumber);

            if (selectedEmployee == null)
            {
                Console.WriteLine("Employee not found.");
                Console.ReadKey();
                return null;
            }

            return selectedEmployee;
        }


        private async Task DisplayEmployeeByEmpNo()
        {
            try
            {
                Console.Clear();

                EmployeeDetailsDto? emp = await SelectEmployeeForDisplay();

                if (emp == null)
                {
                    return;
                }

            
                Console.WriteLine();
                ConsoleTable table = new ConsoleTable(
                    "Employee No",
                    "Name",
                    "DOB",
                    "Email",
                    "Mobile",
                    "Joining Date",
                    "Manager",
                    "Location",
                    "Department",
                    "Role",
                    "Project"
                );

                table.AddRow(
                    emp.EmployeeNumber,
                    $"{emp.FirstName} {emp.LastName}",
                    emp.DOB.ToString("dd-MM-yyyy"),
                    emp.Email,
                    emp.MobileNumber,
                    emp.JoiningDate.ToString("dd-MM-yyyy"),
                    emp.ManagerID,
                    emp.Location,
                    emp.Department,
                    emp.Role,
                    emp.Project
                );

                table.Write();

                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();

            }
            catch (KeyNotFoundException ex)
            {


                Console.WriteLine(ex.Message);
            }
        }
        private async Task<Employee?> SelectEmployee()
        {
            List<Employee> employees = await _employeeService.GetEmployees();
            if (employees == null || employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                Console.ReadKey();
                return null;
            }

            Console.Clear();

            Console.WriteLine("Emp No\t\tFull Name");
            Console.WriteLine("----------------------------------------");

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.EmployeeNumber}\t\t{emp.FirstName} {emp.LastName}");
            }

            Console.Write("\nEnter Employee Number or press 0 to go back: ");
            string? employeeNumber = Console.ReadLine();

            if (employeeNumber == "0")
                return null;

            Employee? selectedEmployee = await _employeeService.GetEmployeeByIdAsync(employeeNumber!);

            if (selectedEmployee == null)
            {
                Console.WriteLine("Employee not found.");
                Console.ReadKey();
                return null;
            }

            return selectedEmployee;
        }

        private async Task<UpdateEmployeeDto?> SelectEmployeeDetails()
        {
            Employee? employee = await SelectEmployee();

            if (employee == null)
                return null;

            return await _employeeService.UpdateEmployeeDetailsById(employee.EmployeeNumber);
        }

        private async Task EditEmployee()
        {
            try
            {
                while (true)
                {
                    UpdateEmployeeDto? employee = await SelectEmployeeDetails();

                    if (employee == null)
                        return;

                    await EditSelectedEmployee(employee);
                }
            }
            catch (KeyNotFoundException ex)
            {


                Console.WriteLine(ex.Message);
            }
        }
     
        private async Task<Location?> SelectLocation()
        {
            List<Location> locations = await _locationService.GetLocations();

            Console.WriteLine("\nSelect Location:");

            int locationIndex = InputReader.SelectFromList(
                locations,
                location => location.LocationName);

            if (locationIndex == -1)
                return null;

            if (locationIndex == -2)
                return null;

            return locations[locationIndex];
        }
        private async Task<Department?> SelectDepartment(int locationId)
        {
            List<Department?> departments =await _locationDepartmentService.GetDepartmentsByLocation(locationId);

            Console.WriteLine("\nSelect Department:");

            int departmentIndex = InputReader.SelectFromList(
                departments,
                department => department.DepartmentName);

            if (departmentIndex == -1)
                return null;

            if (departmentIndex == -2)
                return null;

            return departments[departmentIndex];
        }

        private async Task<Role?> SelectRole(int locationDepartmentId)
        {
            List<Role> allRoles = await _roleService.GetRoles();

            List<Role> availableRoles = allRoles
                .Where(role => role.LocationDepartmentId == locationDepartmentId)
                .ToList();

            Console.WriteLine("\nSelect Role:");

            int roleIndex = InputReader.SelectFromList(
                availableRoles,
                role => role.RoleName);

            if (roleIndex == -1)
                return null;

            if (roleIndex == -2)
                return null;

            return availableRoles[roleIndex];
        }
        private async Task EditSelectedEmployee(UpdateEmployeeDto employee)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("Select field to edit:");
                Console.WriteLine($"1. First Name     : {employee.FirstName}");
                Console.WriteLine($"2. Last Name      : {employee.LastName}");
                Console.WriteLine($"3. Email          : {employee.Email}");
                Console.WriteLine($"4. Mobile         : {employee.MobileNumber}");
                Console.WriteLine($"5. Location       : {employee.Location}");
                Console.WriteLine($"6. Department     : {employee.Department}");
                Console.WriteLine($"7. Role           : {employee.Role}");
                Console.WriteLine($"8. Manager        : {employee.ManagerID}");
                Console.WriteLine($"9. Project        : {employee.Project}");
                Console.WriteLine($"10. Date Of Birth : {employee.DOB:dd-MM-yyyy}");
                Console.WriteLine($"11. Joining Date  : {employee.JoiningDate:dd-MM-yyyy}");
                Console.WriteLine("12. Exit");

                Console.Write("Enter Choice : ");
                string? choice = Console.ReadLine();

                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input.");
                    Console.ReadKey();
                    continue;
                }

                if (option < 1 || option > 12)
                {
                    Console.WriteLine("Invalid option.");
                    Console.ReadKey();
                    continue;
                }
                switch (option)
                {

                    case 1:
                        {
                            string firstName = InputReader.ReadInput(
                                "Enter First Name: ",
                                input => (EmployeeValidation.ValidateName(input, out string errorMessage), errorMessage));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.FirstName = firstName;

                            await _employeeService.UpdateEmployee(employee);
                            Console.WriteLine("First Name updated successfully.");
                            Console.ReadKey();

                            break;
                        }


                    case 2:
                        {
                            string lastName = InputReader.ReadInput(
                                "Enter Last Name: ",
                                input => (EmployeeValidation.ValidateName(input, out string errorMessage), errorMessage));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.LastName = lastName;


                            await _employeeService.UpdateEmployee(employee);
                            Console.WriteLine("Last Name updated successfully.");
                            Console.ReadKey();

                            break;
                        }


                    case 3:
                        {
                            string email = InputReader.ReadInput(
                                "Enter Email: ",
                                input => (EmployeeValidation.ValidateEmail(input, out string errorMessage), errorMessage));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.Email = email;


                            await _employeeService.UpdateEmployee(employee);


                            Console.WriteLine("Email updated successfully.");
                            Console.ReadKey();

                            break;
                        }




                    case 4:
                        {
                            string mobile = InputReader.ReadInput(
                                "Enter Mobile Number: ",
                                input => (EmployeeValidation.ValidateMobile(input, out string errorMessage), errorMessage));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.MobileNumber = string.IsNullOrWhiteSpace(mobile) ? "N/A" : mobile;



                            await _employeeService.UpdateEmployee(employee);


                            Console.WriteLine("Mobile Number updated successfully.");
                            Console.ReadKey();

                            break;
                        }


                    case 5:
                        {
                            Location? selectedLocation = await SelectLocation();

                            if (selectedLocation == null)
                                continue;

                            Department? selectedDepartment =await SelectDepartment(selectedLocation.LocationId);

                            if (selectedDepartment == null)
                                continue;

                            LocationDepartment? locationDepartment =
                                   await _locationDepartmentService.GetLocationDepartment(
                                    selectedLocation.LocationId,
                                    selectedDepartment.DepartmentId);

                            if (locationDepartment == null)
                            {
                                Console.WriteLine("No roles found.");
                                Console.ReadKey();
                                break;
                            }

                            Role? selectedRole = await SelectRole(locationDepartment.LocationDepartmentId);

                            if (selectedRole == null)
                                continue;

                            employee.Location = selectedLocation.LocationName;
                            employee.Department = selectedDepartment.DepartmentName;
                            employee.Role = selectedRole.RoleName;

                            employee.LocationDepartmentId = locationDepartment.LocationDepartmentId;
                            employee.DepartmentId = selectedDepartment.DepartmentId;
                            employee.RoleId = selectedRole.RoleId;

                            await _employeeRoleService.UpdateEmployeeRole(employee.EmployeeNumber, employee.RoleId);

                            Console.WriteLine("Location, Department and Role updated successfully.");
                            Console.ReadKey();

                            break;
                        }
                    case 6:

                        Console.WriteLine("Please start with location to update department");
                        Console.ReadKey();
                        break;


                    case 7:
                        Console.WriteLine("Please start with location to update Role");
                        Console.ReadKey();
                        break;


                    case 8:
                        {
                            
                            List<Employee> managers = (await _employeeService.GetEmployees())
                                                        .Where(e => e.EmployeeNumber != employee.EmployeeNumber)
                                                        .ToList();

                            Console.WriteLine("\nSelect Manager:");

                            int managerIndex = InputReader.SelectFromList(
                                managers,
                                manager => $"{manager.EmployeeNumber} - {manager.FirstName}");

                            if (managerIndex == -1)
                                return;

                            if (managerIndex == -2)
                                continue;

                            Employee selectedManager = managers[managerIndex];

                            employee.ManagerID = selectedManager.EmployeeNumber;

                            await _employeeService.UpdateEmployeeManager(
                                employee.EmployeeNumber,
                                employee.ManagerID);

                            Console.WriteLine("Manager updated successfully.");
                            Console.ReadKey();

                            break;
                        }
                    case 9:
                        {
                            List<Project> projects = await _projectService.GetProjects();

                            Console.WriteLine("\nSelect Project:");

                            int projectIndex = InputReader.SelectFromList(
                                projects,
                                project => project.ProjectName);

                            if (projectIndex == -1)
                                return;

                            if (projectIndex == -2)
                                continue;

                            Project selectedProject = projects[projectIndex];


                            employee.Project = selectedProject.ProjectName;
                            employee.ProjectId = selectedProject.ProjectId;

                            EmployeeProject employeeProject = new EmployeeProject
                            {
                                EmployeeNumber = employee.EmployeeNumber,
                                ProjectId = selectedProject.ProjectId
                            };

                            await _employeeProjectService.UpdateEmployeeProject(employeeProject);

                            Console.WriteLine("Project updated successfully.");
                            Console.ReadKey();

                            break;
                        }
                    case 10:
                        {
                            DateOnly dob = InputReader.ReadDateInput(
                                "Enter Date Of Birth: ",
                                input => (EmployeeValidation.ValidateDate(input, out DateOnly date), date));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.DOB = dob;

                            await _employeeService.UpdateEmployee(employee);

                            Console.WriteLine("Date of Birth updated successfully.");
                            Console.ReadKey();

                            break;
                        }


                    case 11:
                        {
                            DateOnly joiningDate = InputReader.ReadDateInput(
                                "Enter Joining Date: ",
                                input => (EmployeeValidation.ValidateDate(input, out DateOnly date), date));

                            if (InputReader.Action == NavigationAction.GoBack)
                                continue;

                            employee.JoiningDate = joiningDate;

                            await _employeeService.UpdateEmployee(employee);

                            Console.WriteLine("Joining Date updated successfully.");
                            Console.ReadKey();

                            break;
                        }


                    case 12:
                        return;
                }

            }
        }

        private async Task DeleteEmployee()
        {
            try
            {
                Employee? employee = await SelectEmployee();

                if (employee == null)
                {
                    return;
                }

                ConfirmOption confirm = InputReader.ConfirmAction($"Are you sure you want to delete employee {employee.EmployeeNumber}?");

                if (confirm == ConfirmOption.No)
                {
                    Console.WriteLine("Delete cancelled.");
                    Console.ReadKey();
                    return;
                }

                bool deleted = await _employeeService.DeleteEmployee(employee.EmployeeNumber);

                if (deleted)
                {
                    Console.WriteLine("Employee deleted successfully");
                    Console.ReadKey();

                }
                else
                {
                    Console.WriteLine("Fail to delete employee");

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }



























    }
}






