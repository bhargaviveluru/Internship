
using System.Text.RegularExpressions;

namespace EmployeeDirectory.UI.Validations
{
    public static class EmployeeValidation
    {
        public static bool ValidateEmpNo(string empNo, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(empNo))
            {
                errorMessage = "Employee number is required.";
                return false;
            }
            if (!Regex.IsMatch(empNo, @"^TZ\d{4}$"))
            {
                errorMessage = "Employee number must be in format TZ1234 (TZ + 4 digits).";
                return false;
            }
            errorMessage = "";
            return true;
        }
        public static bool ValidateName(string name, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "This field is required.";
                return false;
            }
            if (name.Length > 20)
            {
                errorMessage = "Max 20 characters allowed.";
                return false;
            }
            if (name != name.Trim())
            {
                errorMessage = "No leading or trailing spaces allowed.";
                return false;
            }
            if (!Regex.IsMatch(name, @"^[A-Za-z ]+$"))
            {
                errorMessage = "Only alphabets are allowed.";
                return false;
            }
            if (name.Count(c => c == ' ') > 1)
            {
                errorMessage = "Only one space is allowed.";
                return false;
            }
            if (name.Contains("  "))
            {
                errorMessage = "Multiple consecutive spaces are not allowed.";
                return false;
            }
            errorMessage = "";
            return true;
        }

        public static bool ValidateEmail(string email, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email is required.";
                return false;
            }

            var regex = new Regex(@"^[^@\s]+@(gmail|yahoo|tezo)\.(com|in)$");

            if (!regex.IsMatch(email))
            {
                errorMessage = "Invalid email. Must end with @gmail.com or @gmail.in.";
                return false;
            }

            errorMessage = "";
            return true;
        }


        public static bool ValidateMobile(string mobile, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                errorMessage = "";
                return true;
            }
            if (!Regex.IsMatch(mobile, @"^[0-9]+$"))
            {
                errorMessage = "Only digits are allowed.";
                return false;
            }
            if (mobile.Length != 10)
            {
                errorMessage = "Mobile number must be exactly 10 digits.";
                return false;
            }
            char firstDigit = mobile[0];
            if (firstDigit != '6' && firstDigit != '7' && firstDigit != '8' && firstDigit != '9')
            {
                errorMessage = "Mobile number must start with 6, 7, 8, or 9.";
                return false;
            }

            errorMessage = "";
            return true;
        }
        public static bool ValidateDate(string input, out DateOnly date)
        {
            return DateOnly.TryParseExact(
                input,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out date
            );
        }
        public static bool ValidateManager(string manager, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(manager))
            {
                errorMessage = "";
                return true;
            }

            return ValidateEmpNo(manager, out errorMessage);
        }
        public static bool ValidateProject(string project, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(project))
            {
                errorMessage = "";
                return true;
            }

            if (project.Length > 50)
            {
                errorMessage = "Project name cannot exceed 50 characters.";
                return false;
            }

            errorMessage = "";
            return true;
        }

        public static bool ValidateDOB(DateOnly dob)
        {
            return dob != default && dob <= DateOnly.FromDateTime(DateTime.Today);
       
        }

        public static void ValidateJoiningDate(DateOnly dob, DateOnly joiningDate)
        {
            if (joiningDate <= dob)
            {
                throw new Exception("Joining Date should be greater than DOB");
            }

            if (joiningDate >= DateOnly.FromDateTime(DateTime.Today))
            {
                throw new Exception("Joining Date cannot be future date");
            }
        }
    }
}
