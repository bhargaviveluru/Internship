using EmployeeDirectory.UI.Enums;
using System;
using System.Collections.Generic;
using System.Text;
namespace EmployeeDirectory.UI.Reader
{
    public static class InputReader
    {
        public static NavigationAction Action = NavigationAction.None;

        private static bool HandleNavigation(string input)
        {
            Action = NavigationAction.None;

            if (input == "#")
            {
                Action = NavigationAction.GoBack;
                return true;
            }

            if (input == "$")
            {
                Action = NavigationAction.Exit;
                return true;
            }

            return false;
        }

        public static string ReadInput(
            string message,
            Func<string, (bool isValid, string errorMessage)> validator)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (HandleNavigation(input))
                    return "";

                var result = validator(input);

                if (result.isValid)
                    return input;

                Console.WriteLine(result.errorMessage);
            }
        }

        public static DateTime ReadDateInput(
            string message,
            Func<string, (bool isValid, DateTime value)> validator)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (HandleNavigation(input))
                    return DateTime.MinValue;

                var result = validator(input);

                if (result.isValid)
                    return result.value;

                Console.WriteLine("Invalid date format");
            }
        }

        public static ConfirmOption ConfirmAction(string message)
        {
            while (true)
            {
                Console.Write($"{message} (Y/N): ");
                string input = Console.ReadLine()?.ToUpper();

                if (input == "Y") return ConfirmOption.Yes;
                if (input == "N") return ConfirmOption.No;

                Console.WriteLine("Invalid input.");
            }
        }


        public static int SelectFromList<T>(List<T> items, Func<T, string> display)
        {
            while (true)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {display(items[i])}");
                }

                Console.Write("Enter choice: ");
                string input = Console.ReadLine();

                if (input == "$")
                {
                    var confirmExit = InputReader.ConfirmAction("Are you sure you want to exit?");

                    if (confirmExit == ConfirmOption.Yes)
                        return -1;

                    continue;
                }

                if (input == "#")
                    return -2;

                if (int.TryParse(input, out int choice) &&
                    choice >= 1 && choice <= items.Count)
                {
                    return choice - 1;
                }

                Console.WriteLine("Invalid choice.");
            }
        }
    }
}