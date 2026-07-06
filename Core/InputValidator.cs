/*
    CODE ATTRIBUTION

    TITLE: C# string methods
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/how-to/compare-strings>

    TITLE: Data Sanitization in C#: Security, Performance, and Best Practices
    AUTHOR: Anderson Bueno
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://medium.com/@anderson.buenogod/data-sanitization-in-c-security-performance-and-best-practices-73bca8d88e25>
*/

namespace PROG6221_POE_P3_ST10481447.Core
{
    public static class InputValidator
    {
        public static bool IsValidInput(string? input)
        {
            // This section checks that the user entered meaningful text.
            bool inputHasText = !string.IsNullOrWhiteSpace(input);

            return inputHasText;
        }

        public static string Sanitise(string input)
        {
            // This section prepares the user input for keyword matching.
            string cleanedInput = input.Trim().ToLowerInvariant();

            return cleanedInput;
        }

        public static bool TryValidateName(string? input, out string sanitised, out string error)
        {
            sanitised = string.Empty;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Name cannot be empty. Please enter your name.";
                return false;
            }

            string trimmedName = input.Trim();

            // This section only allows normal name characters.
            foreach (char character in trimmedName)
            {
                bool characterIsValid = char.IsLetter(character) ||
                                        character == ' ' ||
                                        character == '-' ||
                                        character == '\'';

                if (!characterIsValid)
                {
                    error = "Name may only contain letters, spaces, hyphens or apostrophes.";
                    return false;
                }
            }

            if (trimmedName.Length < 2)
            {
                error = "Name must be at least 2 characters long.";
                return false;
            }

            if (trimmedName.Length > 50)
            {
                error = "Name must not exceed 50 characters.";
                return false;
            }

            sanitised = trimmedName;
            return true;
        }
    }
}