
using EmployeeDirectory.UI.Enums;
using EmployeeDirectory.UI.Menu;
namespace EmployeeDirectory.UI
{
     class MainMenu
    {
        private readonly EmployeeMenu _employeemenu;
        private readonly RolesMenu _rolemenu;
        public MainMenu(EmployeeMenu menu, RolesMenu rolemenu)
        {
            _employeemenu = menu;
            _rolemenu = rolemenu;
        }
        public async Task Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Employee Directory ");
                Console.WriteLine("1. Employee Menu");
                Console.WriteLine("2. Role Menu");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine()!.Trim() ;
             
                if (!int.TryParse(choice, out int option))
                {
                    Console.WriteLine("Invalid input. Enter numbers only.");
                    Console.ReadLine();
                    continue;
                }
                switch ((MainMenuOption)option)
                {
                    case MainMenuOption.EmployeeMenu:

                        try
                        {
                            await _employeemenu.Run();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error in Employee Menu.");
                            Console.WriteLine(ex.Message);
                            Console.ReadLine();
                        }
                        break;

                    case MainMenuOption.RoleMenu:
                        try
                        {
                            await _rolemenu.show();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error in Role Menu.");
                            Console.WriteLine(ex.Message);
                            Console.ReadLine();
                        }
                        break;

                    case MainMenuOption.Exit:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Press Enter to continue.");
                        Console.ReadLine();
                        break;
                }

            }
        }
        }
    }

