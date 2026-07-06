
/*
    CODE ATTRIBUTION

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>

    TITLE: DateTime Struct
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.datetime>
*/

using System;

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class ActivityLogEntry
    {
        // This property stores the date and time when the activity happened.
        public DateTime Timestamp { get; set; }

        // This property stores the category of the action, such as Task, Quiz, NLP or Chat.
        public string ActionType { get; set; }

        // This property stores a short explanation of what happened.
        public string Description { get; set; }

        public ActivityLogEntry(string actionType, string description)
        {
            // This constructor creates a new activity log entry with the current time.
            Timestamp = DateTime.Now;
            ActionType = actionType;
            Description = description;
        }

        public string GetDisplayText()
        {
            // This method formats the activity entry for display in the GUI.
            string displayText =
                Timestamp.ToString("HH:mm:ss") +
                " | " +
                ActionType +
                " | " +
                Description;

            return displayText;
        }

        public override string ToString()
        {
            // This override makes the activity entry display neatly inside WPF list controls.
            return GetDisplayText();
        }
    }
}
