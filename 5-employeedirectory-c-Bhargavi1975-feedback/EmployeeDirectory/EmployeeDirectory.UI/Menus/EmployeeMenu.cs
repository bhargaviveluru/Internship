using EmployeeDirectory.BLL.Interfaces;
using EmployeeDirectory.BLL.Validations;
using EmployeeDirectory.Entities.Models;
using EmployeeDirectory.UI.Enums;
using EmployeeDirectory.UI.Reader;
using System;
namespace EmployeeDirectory.UI.Menus
{
    public class EmployeeMenu 
    {
        private readonly IEmployeeService _service;
        private readonly ILocationService _locationService;
        private readonly IDepartmentService _departmentService;
        private readonly IJobTitleService _jobTitleService;

        public EmployeeMenu(IEmployeeService service,ILocationService locationService,IDepartmentService departmentService,IJobTitleService jobTitleService)
        {
            _service = service;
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
                Console.WriteLine("Employee Menu ");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Display One");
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

                        AddEmployee();
                        break;

                    case EmployeeMenuOption.DisplayOne:

                        DisplayEmployeeByEmpNo();
                        break;

                    case EmployeeMenuOption.DisplayAll:

                        DisplayAllEmployees();
                        break;

                    case EmployeeMenuOption.EditEmployee:

                        EditEmployee();
                        break;

                    case EmployeeMenuOption.DeleteEmployee:

                        DeleteEmployee();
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



        int selectedLocationId = 0;
        int selectedDepartmentId = 0;
        private void AddEmployee()
        {
            
            Console.WriteLine("Choose below options if need!");
            Console.WriteLine("1.# => Press # for Go Back");
            Console.WriteLine("2.$ => Press $ for Exit Form");

            Employee emp = new Employee();

            int currentStep = 1;

            while (true)
            {
                switch (currentStep)
                {
                    case 1:
                        emp.FirstName = InputReader.ReadInput("Enter First Name *: ",input => (EmployeeValidation.ValidateName(input, out string err), err));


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

                        emp.LastName = InputReader.ReadInput(
                            "Enter Last Name *: ",
                            input => (EmployeeValidation.ValidateName(input, out string err), err)
                        );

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
                        emp.Email = InputReader.ReadInput("Enter Email *: ",input => (EmployeeValidation.ValidateEmail(input, out string err),err));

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
                            input => (EmployeeValidation.ValidateMobile(input, out string err), err)
                        );

                        emp.Mobile = string.IsNullOrWhiteSpace(mobile) ? "N/A" : mobile;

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
                        //var locations = _locationService.GetLocations();
                        List<Location> locations = null;

                        try
                        {
                            locations = _locationService.GetLocations();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error loading locations.");
                            Console.WriteLine(ex.Message);
                            return;
                        }
                        Console.WriteLine("\nSelect Location:");

                        int locIndex = InputReader.SelectFromList(locations, l => l.Name);
                        if (locIndex == -1) return;
                        if (locIndex == -2)
                        {
                            currentStep--;
                            break;
                        }
                        emp.Location = locations[locIndex].Name;
                        selectedLocationId = locations[locIndex].Id;
                        currentStep++;
                        break;

                    case 6:
                       
                        List<Department> departments = null;

                        try
                        {
                            departments = _departmentService.GetDepartmentsByLocation(selectedLocationId);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error loading departments.");
                            Console.WriteLine(ex.Message);
                            return;
                        }
                        Console.WriteLine("\nSelect Department:");
                        int deptIndex = InputReader.SelectFromList(departments, d => d.Name);
                        if (deptIndex == -1) return;
                        if (deptIndex == -2)
                        {
                            currentStep--;
                            break;
                        }
                        emp.Department = departments[deptIndex].Name;
                        selectedDepartmentId = departments[deptIndex].Id;
                        currentStep++;
                        break;

                    case 7:

                        var jobs = _jobTitleService.GetJobsByDepartment(selectedDepartmentId);

                        Console.WriteLine("\nSelect Job Title:");
                        int jobIndex = InputReader.SelectFromList(jobs, j => j.Title);
                        if (jobIndex == -1) return;
                        if (jobIndex == -2)
                        {
                            currentStep--;
                            break;
                        }
                        emp.JobTitle = jobs[jobIndex].Title;
                        currentStep++;
                        break;

                    case 8:
                        string manager = InputReader.ReadInput("Enter Manager: ",
                            input =>
    {
                               if (string.IsNullOrWhiteSpace(input))
                                   return (true, "");

                               return (EmployeeValidation.ValidateManager(input), "Invalid manager");
                         });

                        emp.Manager = string.IsNullOrWhiteSpace(manager) ? "N/A" : manager;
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

                    case 9:

                        string project = InputReader.ReadInput("Enter Project: ",input =>
                        {
                              if (string.IsNullOrWhiteSpace(input))
                                 return (true, "");

                              return (EmployeeValidation.ValidateProject(input), "Invalid project");
                        });

                        emp.Project = string.IsNullOrWhiteSpace(project) ? "N/A" : project;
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

                    case 10:
                        emp.DateOfBirth = InputReader.ReadDateInput("Enter Date Of Birth (yyyy-MM-dd): ",input =>
                        {
                              bool isValid = EmployeeValidation.ValidateDate(input, out DateTime date);
                              return (isValid, date);
                         });



                        if (InputReader.Action == NavigationAction.Exit)
                            return;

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
                                emp.JoiningDate = InputReader.ReadDateInput("Enter Joining Date (yyyy-MM-dd): ",
                                 input =>
                                 {
                                     bool isValid = EmployeeValidation.ValidateDate(input, out DateTime date);
                                     return (isValid, date);
                                 });
                               
                                EmployeeValidation.ValidateJoiningDate(emp.DateOfBirth, emp.JoiningDate);

                                if (InputReader.Action == NavigationAction.Exit)
                                    return;

                                if (InputReader.Action == NavigationAction.GoBack)
                                {
                                    currentStep--;
                                    continue;
                                }

                                EmployeeValidation.ValidateJoiningDate(emp.DateOfBirth, emp.JoiningDate);
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        currentStep++;
                        break;

                    case 12:
                        Console.WriteLine("CONFIRM TO SAVE FORM");
                        Console.WriteLine("1. Save Employee");
                        Console.WriteLine("2. Cancel");
                        Console.Write("Enter Choice: ");
                        string saveChoice = Console.ReadLine();
                        if (saveChoice == "1")
                        {
                            var confirmSave = InputReader.ConfirmAction("Are you sure you want to save employee?");

                            if (confirmSave == ConfirmOption.Yes)
                            {
                                try
                                {
                                    _service.AddEmployee(emp);

                                    Console.WriteLine("Employee Added Successfully.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Failed to add employee.");
                                    Console.WriteLine(ex.Message);
                                }

                                Console.ReadLine();
                                return;
                            }
                            continue;
                        }

                        else if (saveChoice == "2")
                        {
                            currentStep--;
                            continue;
                        }

                        else
                        {
                            Console.WriteLine("Invalid choice.");
                            continue;
                        }

                }
            }
        }
        private void DisplayEmployeeByEmpNo()
        {
            try
            {

                var emp = SelectEmployee();

                if (emp == null)
                    return;

                Console.WriteLine($"Emp No         : {emp.EmpNo}");
                Console.WriteLine($"Full Name      : {emp.FullName}");
                Console.WriteLine($"Date Of Birth  : {emp.DateOfBirth:yyyy-MM-dd}");
                Console.WriteLine($"Email          : {emp.Email}");
                Console.WriteLine($"Job Title      : {emp.JobTitle}");
                Console.WriteLine($"Department     : {emp.Department}");
                Console.WriteLine($"Location       : {emp.Location}");
                Console.WriteLine($"Mobile         : {emp.Mobile}");
                Console.WriteLine($"Joining Date   : {emp.JoiningDate:yyyy-MM-dd}");
                Console.WriteLine($"Manager Name   : {emp.Manager}");
                Console.WriteLine($"Project Name   : {emp.Project}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while fetching employees.");
                Console.WriteLine(ex.Message);
            }

            Console.ReadLine();
        }

        private void DisplayAllEmployees()
        {
            try
            {
                Console.WriteLine("All Employee Details");

                var employees = _service.GetEmployeeList();

                if (employees == null || employees.Count == 0)
                {
                    Console.WriteLine("No employees found.");
                    Console.ReadLine();
                    return;
                }

                foreach (var emp in employees)
                {
                    Console.WriteLine("----------------");
                    Console.WriteLine($"Emp No        : {emp.EmpNo}");
                    Console.WriteLine($"Full Name     : {emp.FullName}");
                    Console.WriteLine($"Job Title     : {emp.JobTitle}");
                    Console.WriteLine($"Department    : {emp.Department}");
                    Console.WriteLine($"Location      : {emp.Location}");
                    Console.WriteLine($"Joining Date  : {emp.JoiningDate:yyyy-MM-dd}");
                    Console.WriteLine($"Manager Name  : {emp.Manager}");
                    Console.WriteLine($"Project Name  : {emp.Project}");
                    Console.WriteLine("----------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while displaying employees.");
                Console.WriteLine(ex.Message);
            }

            Console.ReadLine();
        }

        private Employee SelectEmployee()
        {
            var employees = _service.GetAllEmployees();

            if (employees == null || employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                Console.ReadLine();
                return null;
            }

            Console.Clear();


            Console.WriteLine("Emp No\t\tFull Name");
            Console.WriteLine("--------------------------------");

            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.EmpNo}\t\t{emp.FirstName} {emp.LastName}");
            }

            Console.Write("\nEnter Emp No or press 0 to go back: ");
            string empNo = Console.ReadLine();

            if (empNo == "0")
                return null;

            var selected = employees.FirstOrDefault(e => e.EmpNo == empNo);

            if (selected == null)
            {
                Console.WriteLine("Employee not found.");
                Console.ReadLine();
                return null;
            }

            return selected;
        }


        private void EditEmployee()
        {
            try
            {
                while (true)
                {

                    var empToEdit = SelectEmployee();

                    if (empToEdit == null)
                        return;

                    EditSelectedEmployee(empToEdit);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while editing employee.");
                Console.WriteLine(ex.Message);
            }
        }


        private void EditSelectedEmployee(Employee emp)
        {

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select field to edit:");
                Console.WriteLine($"1. First Name     : {emp.FirstName}");
                Console.WriteLine($"2. Last Name      : {emp.LastName}");
                Console.WriteLine($"3. Email          : {emp.Email}");
                Console.WriteLine($"4. Mobile         : {emp.Mobile}");
                Console.WriteLine($"5. Location       : {emp.Location}");
                Console.WriteLine($"6. Job Title      : {emp.JobTitle}");
                Console.WriteLine($"7. Department     : {emp.Department}");
                Console.WriteLine($"8. Manager        : {emp.Manager}");
                Console.WriteLine($"9. Project        : {emp.Project}");
                Console.WriteLine($"10. Date of Birth : {emp.DateOfBirth}");
                Console.WriteLine($"11. Joining Date  : {emp.JoiningDate}");
                Console.WriteLine("12. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine()!;
                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input. Enter numbers only.");
                    Console.ReadLine();
                    continue;
                }
                if (option < 1 || option > 12)
                {
                    Console.WriteLine("Invalid option. Try again.");
                    Console.ReadLine();
                    continue;
                }
                Console.WriteLine("Press # to  discard selected option");
                switch (choice)
                {

                    case "1":
                        var firstName = InputReader.ReadInput(
                            "Enter First Name: ",
                            input => (EmployeeValidation.ValidateName(input, out string err), err)
                        );

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.FirstName = firstName;
                        break;

                    case "2":
                        var lastName = InputReader.ReadInput(
                            "Enter Last Name: ",
                            input => (EmployeeValidation.ValidateName(input, out string err), err)
                        );

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.LastName = lastName;
                        break;

                    case "3":
                        var email = InputReader.ReadInput("Enter Email: ",input => (EmployeeValidation.ValidateEmail(input, out string err),err));
                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.Email = email;
                        break;

                    case "4":
                        var mobile = InputReader.ReadInput("Enter Mobile: ",input => (EmployeeValidation.ValidateMobile(input, out string err), err));
                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.Mobile = string.IsNullOrWhiteSpace(mobile) ? "N/A" : mobile;
                        break;

                    case "8":
                        var manager = InputReader.ReadInput(
                            "Enter Manager: ",
                            input =>
                            {
                                if (string.IsNullOrWhiteSpace(input)) return (true, "");
                                return (EmployeeValidation.ValidateManager(input), "Invalid manager");
                            });

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.Manager = string.IsNullOrWhiteSpace(manager) ? "N/A" : manager;
                        break;

                    case "9":
                        var project = InputReader.ReadInput(
                            "Enter Project: ",
                            input =>
                            {
                                if (string.IsNullOrWhiteSpace(input)) return (true, "");
                                return (EmployeeValidation.ValidateProject(input), "Invalid project");
                            });

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.Project = string.IsNullOrWhiteSpace(project) ? "N/A" : project;
                        break;

                    case "10":
                        var dob = InputReader.ReadDateInput(
                            "Enter Date Of Birth: ",
                            input => (EmployeeValidation.ValidateDate(input, out DateTime d), d)
                        );

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.DateOfBirth = dob;
                        break;

                    case "11":
                        var joiningDate = InputReader.ReadDateInput(
                            "Enter Joining Date: ",
                            input => (EmployeeValidation.ValidateDate(input, out DateTime d), d)
                        );

                        if (InputReader.Action == NavigationAction.GoBack) continue;
                        emp.JoiningDate = joiningDate;
                        break;

                    case "12":
                        return;
                }
                try
                {

                    _service.UpdateEmployee(emp);
                    Console.WriteLine("Employee updated successfully.");
                    Console.ReadLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Employee update failed");
                    Console.WriteLine(ex.Message);

                }
            }
        }

        private void DeleteEmployee()
        {
            try
            {
                while (true)
                {

                    var empToDelete = SelectEmployee();

                    if (empToDelete == null)
                        return;

                    var confirm = InputReader.ConfirmAction($"Are you sure you want to delete {empToDelete.FirstName}?");

                    if (confirm == ConfirmOption.Yes)
                    {
                        _service.DeleteEmployee(empToDelete.EmpNo);
                        Console.WriteLine("Employee deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Delete cancelled.");
                    }

                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while loading employees");
                Console.WriteLine(ex.Message);
            }
        }



    }
}

