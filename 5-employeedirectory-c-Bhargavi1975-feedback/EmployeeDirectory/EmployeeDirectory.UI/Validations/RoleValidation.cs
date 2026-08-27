
using System.Text.RegularExpressions;
namespace EmployeeDirectory.BLL.Validations
{
    public static class RoleValidation
    {
        public static bool ValidateText(string input, bool isRequired, out string errorMessage)
        {
            if (isRequired && string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "This field is required.";
                return false;
            }
            if (!isRequired && string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "";
                return true;
            }
            if (!Regex.IsMatch(input, @"^[a-zA-Z\s]+$"))
            {
                errorMessage = "Only alphabets allowed.";
                return false;
            }
            errorMessage = "";
            return true;
        }
    }
}

