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

    TITLE: DateTime Struct
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.datetime>
*/

using System;

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class CyberTask
    {
        // This property gives each task a unique number from the MySQL database.
        public int TaskId { get; set; }

        // This property stores the main task name.
        public string Title { get; set; }

        // This property stores the detailed task description.
        public string Description { get; set; }

        // This property stores an optional reminder date selected by the user.
        public DateTime? ReminderDate { get; set; }

        // This property stores whether the task has been completed or not.
        public bool IsCompleted { get; set; }

        // This property stores when the task was created.
        public DateTime CreatedDate { get; set; }

        // This property stores when the task was completed.
        public DateTime? CompletedDate { get; set; }

        public CyberTask(int taskId, string title, string description, DateTime? reminderDate)
        {
            // This constructor is used when a new task is created before it is saved.
            TaskId = taskId;
            Title = title;
            Description = description;
            ReminderDate = reminderDate;
            IsCompleted = false;
            CreatedDate = DateTime.Now;
            CompletedDate = null;
        }

        public CyberTask(
            int taskId,
            string title,
            string description,
            DateTime? reminderDate,
            bool isCompleted,
            DateTime createdDate,
            DateTime? completedDate)
        {
            // This constructor is used when a task is loaded from the MySQL database.
            TaskId = taskId;
            Title = title;
            Description = description;
            ReminderDate = reminderDate;
            IsCompleted = isCompleted;
            CreatedDate = createdDate;
            CompletedDate = completedDate;
        }

        public void MarkAsCompleted()
        {
            // This method marks the task as complete in memory.
            IsCompleted = true;
            CompletedDate = DateTime.Now;
        }

        public void MarkAsIncomplete()
        {
            // This method allows the task to be moved back to incomplete in memory.
            IsCompleted = false;
            CompletedDate = null;
        }

        public string GetStatusText()
        {
            // This method returns a simple status label for the task.
            if (IsCompleted)
            {
                return "Completed";
            }

            return "Pending";
        }

        public string GetReminderText()
        {
            // This method formats the reminder date for display in the GUI.
            if (ReminderDate.HasValue)
            {
                return ReminderDate.Value.ToString("dd MMMM yyyy");
            }

            return "No reminder set";
        }

        public string GetDisplayText()
        {
            // This method creates a readable task summary for the GUI list and chatbot responses.
            string displayText =
                "#" + TaskId +
                " | " + Title +
                " | Description: " + Description +
                " | Status: " + GetStatusText() +
                " | Reminder: " + GetReminderText();

            return displayText;
        }

        public override string ToString()
        {
            // This override makes the task display neatly inside WPF list controls.
            return GetDisplayText();
        }
    }
}