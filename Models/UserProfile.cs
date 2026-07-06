/*
    CODE ATTRIBUTION

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>

    TITLE: Properties
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties>
*/

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class UserProfile
    {
        // This property stores the user's name for personalised chatbot responses.
        public string Name { get; set; }

        // This property stores the cybersecurity topic the user is interested in.
        public string FavouriteTopic { get; set; }

        // This property stores the previous topic so follow-up questions can continue naturally.
        public string LastTopic { get; set; }

        public UserProfile(string name)
        {
            // This section sets up the user's profile for the current chatbot session.
            Name = name;
            FavouriteTopic = string.Empty;
            LastTopic = string.Empty;
        }
    }
}