/*
    CODE ATTRIBUTION

    TITLE: List<T> Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1>

    TITLE: LINQ
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/linq/>

    TITLE: StringBuilder Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder>
*/

using PROG6221_POE_P3_ST10481447.Data;
using PROG6221_POE_P3_ST10481447.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PROG6221_POE_P3_ST10481447.Core
{
    public class TaskManager
    {
        // This field stores the repository that communicates with the MySQL database.
        private readonly TaskRepository _taskRepository;

        // This field stores whether the MySQL database is available.
        private bool _databaseIsAvailable;

        // This field stores database status feedback for the GUI.
        private string _databaseStatusMessage;

        public TaskManager()
        {
            // This constructor prepares the task manager and checks the MySQL database.
            _taskRepository = new TaskRepository();
            _databaseIsAvailable = false;
            _databaseStatusMessage = string.Empty;

            InitialiseDatabase();
        }

        public bool IsDatabaseAvailable()
        {
            // This method tells the GUI whether MySQL is connected successfully.
            return _databaseIsAvailable;
        }

        public string GetDatabaseStatusMessage()
        {
            // This method returns the latest database status message.
            return _databaseStatusMessage;
        }

        public CyberTask AddTask(string title, string description, DateTime? reminderDate)
        {
            // This method creates and stores a new cybersecurity task in MySQL.
            EnsureDatabaseIsAvailable();

            string cleanedTitle = CleanTaskText(title);
            string cleanedDescription = CleanTaskText(description);

            if (string.IsNullOrWhiteSpace(cleanedTitle))
            {
                throw new InvalidOperationException("The task title cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(cleanedDescription))
            {
                cleanedDescription = "No extra description was provided.";
            }

            CyberTask cyberTask = _taskRepository.AddTask(
                cleanedTitle,
                cleanedDescription,
                reminderDate);

            return cyberTask;
        }

        public bool TryCompleteTask(int taskId, out CyberTask? completedTask)
        {
            // This method marks a task as completed in MySQL.
            completedTask = null;

            if (!_databaseIsAvailable)
            {
                return false;
            }

            bool taskWasCompleted = _taskRepository.TryCompleteTask(taskId, out completedTask);

            return taskWasCompleted;
        }

        public bool TryReopenTask(int taskId, out CyberTask? reopenedTask)
        {
            // This method moves a completed task back to pending in MySQL.
            reopenedTask = null;

            if (!_databaseIsAvailable)
            {
                return false;
            }

            bool taskWasReopened = _taskRepository.TryReopenTask(taskId, out reopenedTask);

            return taskWasReopened;
        }

        public bool TryDeleteTask(int taskId, out CyberTask? deletedTask)
        {
            // This method deletes a task from MySQL.
            deletedTask = null;

            if (!_databaseIsAvailable)
            {
                return false;
            }

            bool taskWasDeleted = _taskRepository.TryDeleteTask(taskId, out deletedTask);

            return taskWasDeleted;
        }

        public CyberTask? FindTaskById(int taskId)
        {
            // This method searches the MySQL database for a task with the matching ID.
            if (!_databaseIsAvailable)
            {
                return null;
            }

            try
            {
                CyberTask matchingTask = _taskRepository.FindTaskById(taskId);
                return matchingTask;
            }
            catch
            {
                return null;
            }
        }

        public List<CyberTask> GetAllTasks()
        {
            // This method returns all tasks from the MySQL database.
            if (!_databaseIsAvailable)
            {
                return new List<CyberTask>();
            }

            List<CyberTask> allTasks = _taskRepository.GetAllTasks();

            return allTasks;
        }

        public List<CyberTask> GetPendingTasks()
        {
            // This method returns only tasks that are not completed.
            List<CyberTask> pendingTasks = GetAllTasks()
                .Where(task => task.IsCompleted == false)
                .ToList();

            return pendingTasks;
        }

        public List<CyberTask> GetCompletedTasks()
        {
            // This method returns only completed tasks.
            List<CyberTask> completedTasks = GetAllTasks()
                .Where(task => task.IsCompleted)
                .ToList();

            return completedTasks;
        }

        public string BuildTaskSummaryText()
        {
            // This method builds a readable summary of all tasks stored in MySQL.
            if (!_databaseIsAvailable)
            {
                return _databaseStatusMessage;
            }

            List<CyberTask> cyberTasks = GetAllTasks();

            if (cyberTasks.Count == 0)
            {
                return "You do not have any cybersecurity tasks yet.";
            }

            StringBuilder taskSummaryBuilder = new StringBuilder();

            taskSummaryBuilder.AppendLine("Here are your current cybersecurity tasks from the MySQL database:");
            taskSummaryBuilder.AppendLine();

            foreach (CyberTask cyberTask in cyberTasks)
            {
                taskSummaryBuilder.AppendLine("- " + cyberTask.GetDisplayText());
            }

            string completedSummary = taskSummaryBuilder.ToString();

            return completedSummary;
        }

        public string BuildReminderSummaryText()
        {
            // This method builds a readable list of tasks that have reminder dates in MySQL.
            if (!_databaseIsAvailable)
            {
                return _databaseStatusMessage;
            }

            List<CyberTask> tasksWithReminders = GetAllTasks()
                .Where(task => task.ReminderDate.HasValue)
                .OrderBy(task => task.ReminderDate)
                .ToList();

            if (tasksWithReminders.Count == 0)
            {
                return "There are no task reminders set yet.";
            }

            StringBuilder reminderSummaryBuilder = new StringBuilder();

            reminderSummaryBuilder.AppendLine("Here are your cybersecurity reminders from the MySQL database:");
            reminderSummaryBuilder.AppendLine();

            foreach (CyberTask cyberTask in tasksWithReminders)
            {
                reminderSummaryBuilder.AppendLine("- " + cyberTask.Title + " | Reminder: " + cyberTask.GetReminderText());
            }

            string completedReminderSummary = reminderSummaryBuilder.ToString();

            return completedReminderSummary;
        }

        public bool HasTasks()
        {
            // This method checks whether any tasks currently exist in MySQL.
            bool tasksExist = GetAllTasks().Count > 0;

            return tasksExist;
        }

        private void InitialiseDatabase()
        {
            // This method checks that the MySQL database and table are ready.
            try
            {
                _taskRepository.EnsureDatabaseSetup();
                _databaseIsAvailable = true;
                _databaseStatusMessage = "MySQL task database connected successfully.";
            }
            catch (Exception exception)
            {
                _databaseIsAvailable = false;
                _databaseStatusMessage =
                    "MySQL task database is not connected. Please check that MySQL is running and that the username and password in Data/DatabaseConnection.cs are correct. Error: " +
                    exception.Message;
            }
        }

        private void EnsureDatabaseIsAvailable()
        {
            // This method prevents task actions from running when MySQL is not connected.
            if (!_databaseIsAvailable)
            {
                throw new InvalidOperationException(_databaseStatusMessage);
            }
        }

        private string CleanTaskText(string inputText)
        {
            // This method trims task text and protects the database from blank spacing.
            if (string.IsNullOrWhiteSpace(inputText))
            {
                return string.Empty;
            }

            string cleanedText = inputText.Trim();

            return cleanedText;
        }
    }
}