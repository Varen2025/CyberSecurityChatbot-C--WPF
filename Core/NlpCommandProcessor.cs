/*
    CODE ATTRIBUTION

    TITLE: C# string methods
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/csharp/how-to/compare-strings>

    TITLE: DateTime Struct
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.datetime>
*/

using PROG6221_POE_P3_ST10481447.Models;
using System;

namespace PROG6221_POE_P3_ST10481447.Core
{
    public class NlpCommandProcessor
    {
        // This field stores the task manager used to update tasks in MySQL.
        private readonly TaskManager _taskManager;

        // This field stores the activity logger used to record user actions.
        private readonly ActivityLogger _activityLogger;

        public NlpCommandProcessor(TaskManager taskManager, ActivityLogger activityLogger)
        {
            // This constructor receives the task manager and activity logger so NLP commands can update them.
            _taskManager = taskManager;
            _activityLogger = activityLogger;
        }

        public NlpCommandResult ProcessCommand(string userInput)
        {
            // This method simulates NLP by checking the user's message for command-style phrases.
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return BuildNotHandledResult();
            }

            string cleanedInput = userInput.Trim().ToLowerInvariant();

            if (IsActivityLogCommand(cleanedInput))
            {
                string activityLogText = _activityLogger.BuildActivityLogText();

                _activityLogger.AddActivity(
                    "Activity Log",
                    "User asked to view recent chatbot actions.");

                return new NlpCommandResult(
                    true,
                    activityLogText,
                    false,
                    true,
                    false);
            }

            if (IsTaskCompleteCommand(cleanedInput))
            {
                return CompleteTaskFromNaturalLanguage(cleanedInput);
            }

            if (IsTaskDeleteCommand(cleanedInput))
            {
                return DeleteTaskFromNaturalLanguage(cleanedInput);
            }

            if (IsTaskListCommand(cleanedInput))
            {
                string taskSummary = _taskManager.BuildTaskSummaryText();

                _activityLogger.AddActivity(
                    "Task",
                    "User asked to view cybersecurity tasks from MySQL.");

                return new NlpCommandResult(
                    true,
                    taskSummary,
                    true,
                    true,
                    false);
            }

            if (IsReminderListCommand(cleanedInput))
            {
                string reminderSummary = _taskManager.BuildReminderSummaryText();

                _activityLogger.AddActivity(
                    "Reminder",
                    "User asked to view task reminders from MySQL.");

                return new NlpCommandResult(
                    true,
                    reminderSummary,
                    true,
                    true,
                    false);
            }

            if (IsQuizStartCommand(cleanedInput))
            {
                _activityLogger.AddActivity(
                    "Quiz",
                    "User requested to start the cybersecurity quiz.");

                return new NlpCommandResult(
                    true,
                    "Starting the cybersecurity quiz. Use the Quiz tab to answer each question.",
                    false,
                    true,
                    true);
            }

            if (IsTaskAddCommand(cleanedInput))
            {
                NlpCommandResult taskResult = AddTaskFromNaturalLanguage(cleanedInput);

                return taskResult;
            }

            return BuildNotHandledResult();
        }

        private NlpCommandResult AddTaskFromNaturalLanguage(string cleanedInput)
        {
            // This method extracts a simple task title from natural language text and stores it in MySQL.
            string taskTitle = ExtractTaskTitle(cleanedInput);

            if (string.IsNullOrWhiteSpace(taskTitle))
            {
                return new NlpCommandResult(
                    true,
                    "I noticed that you want to add a task, but I could not find the task title. Try typing: add a task to enable two-factor authentication.",
                    false,
                    false,
                    false);
            }

            DateTime? reminderDate = DetectReminderDate(cleanedInput);

            try
            {
                CyberTask newTask = _taskManager.AddTask(
                    taskTitle,
                    "Created from chatbot natural language command.",
                    reminderDate);

                string responseMessage =
                    "Task added successfully to MySQL:\n" +
                    newTask.GetDisplayText();

                if (reminderDate.HasValue)
                {
                    responseMessage = responseMessage + "\nI also added a reminder date for this task.";
                }

                _activityLogger.AddActivity(
                    "Natural Language Task",
                    "Added task to MySQL from command: " + newTask.Title);

                return new NlpCommandResult(
                    true,
                    responseMessage,
                    true,
                    true,
                    false);
            }
            catch (Exception exception)
            {
                return new NlpCommandResult(
                    true,
                    "The task could not be added because the MySQL database is not available. " + exception.Message,
                    true,
                    true,
                    false);
            }
        }

        private NlpCommandResult CompleteTaskFromNaturalLanguage(string cleanedInput)
        {
            // This method completes a task when the user types a command such as complete task 1.
            int taskId = ExtractTaskId(cleanedInput);

            if (taskId <= 0)
            {
                return new NlpCommandResult(
                    true,
                    "Please include the task number you want to complete. Example: complete task 1.",
                    false,
                    false,
                    false);
            }

            bool taskWasCompleted = _taskManager.TryCompleteTask(
                taskId,
                out CyberTask? completedTask);

            if (!taskWasCompleted || completedTask == null)
            {
                return new NlpCommandResult(
                    true,
                    "I could not find that task in the MySQL database.",
                    true,
                    false,
                    false);
            }

            _activityLogger.AddActivity(
                "Natural Language Task",
                "Completed task in MySQL from command: " + completedTask.Title);

            return new NlpCommandResult(
                true,
                "Task completed in MySQL: " + completedTask.Title,
                true,
                true,
                false);
        }

        private NlpCommandResult DeleteTaskFromNaturalLanguage(string cleanedInput)
        {
            // This method deletes a task when the user types a command such as delete task 1.
            int taskId = ExtractTaskId(cleanedInput);

            if (taskId <= 0)
            {
                return new NlpCommandResult(
                    true,
                    "Please include the task number you want to delete. Example: delete task 1.",
                    false,
                    false,
                    false);
            }

            bool taskWasDeleted = _taskManager.TryDeleteTask(
                taskId,
                out CyberTask? deletedTask);

            if (!taskWasDeleted || deletedTask == null)
            {
                return new NlpCommandResult(
                    true,
                    "I could not find that task in the MySQL database.",
                    true,
                    false,
                    false);
            }

            _activityLogger.AddActivity(
                "Natural Language Task",
                "Deleted task from MySQL using command: " + deletedTask.Title);

            return new NlpCommandResult(
                true,
                "Task deleted from MySQL: " + deletedTask.Title,
                true,
                true,
                false);
        }

        private int ExtractTaskId(string cleanedInput)
        {
            // This method finds a number inside the user's command.
            string[] inputParts = cleanedInput.Split(' ');

            foreach (string inputPart in inputParts)
            {
                bool numberWasFound = int.TryParse(inputPart, out int taskId);

                if (numberWasFound)
                {
                    return taskId;
                }
            }

            return -1;
        }

        private string ExtractTaskTitle(string cleanedInput)
        {
            // This method removes common command words so the remaining text becomes the task title.
            string taskTitle = cleanedInput;

            taskTitle = taskTitle.Replace("add a task to", string.Empty);
            taskTitle = taskTitle.Replace("add task to", string.Empty);
            taskTitle = taskTitle.Replace("add a task", string.Empty);
            taskTitle = taskTitle.Replace("create a task to", string.Empty);
            taskTitle = taskTitle.Replace("create task to", string.Empty);
            taskTitle = taskTitle.Replace("remind me to", string.Empty);
            taskTitle = taskTitle.Replace("set a reminder to", string.Empty);

            taskTitle = taskTitle.Replace("today", string.Empty);
            taskTitle = taskTitle.Replace("tomorrow", string.Empty);
            taskTitle = taskTitle.Replace("next week", string.Empty);
            taskTitle = taskTitle.Replace("in 7 days", string.Empty);
            taskTitle = taskTitle.Replace("in seven days", string.Empty);

            taskTitle = taskTitle.Trim();

            return taskTitle;
        }

        private DateTime? DetectReminderDate(string cleanedInput)
        {
            // This method detects simple reminder words and converts them into dates.
            if (cleanedInput.Contains("today", StringComparison.OrdinalIgnoreCase))
            {
                return DateTime.Today;
            }

            if (cleanedInput.Contains("tomorrow", StringComparison.OrdinalIgnoreCase))
            {
                return DateTime.Today.AddDays(1);
            }

            if (cleanedInput.Contains("next week", StringComparison.OrdinalIgnoreCase))
            {
                return DateTime.Today.AddDays(7);
            }

            if (cleanedInput.Contains("in 7 days", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("in seven days", StringComparison.OrdinalIgnoreCase))
            {
                return DateTime.Today.AddDays(7);
            }

            return null;
        }

        private bool IsTaskAddCommand(string cleanedInput)
        {
            // This method checks whether the user wants to add a new cybersecurity task.
            bool isTaskAddCommand =
                cleanedInput.Contains("add a task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("add task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("create a task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("create task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("remind me to", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("set a reminder", StringComparison.OrdinalIgnoreCase);

            return isTaskAddCommand;
        }

        private bool IsTaskCompleteCommand(string cleanedInput)
        {
            // This method checks whether the user wants to complete a task.
            bool isTaskCompleteCommand =
                cleanedInput.Contains("complete task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("mark task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("finish task", StringComparison.OrdinalIgnoreCase);

            return isTaskCompleteCommand;
        }

        private bool IsTaskDeleteCommand(string cleanedInput)
        {
            // This method checks whether the user wants to delete a task.
            bool isTaskDeleteCommand =
                cleanedInput.Contains("delete task", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("remove task", StringComparison.OrdinalIgnoreCase);

            return isTaskDeleteCommand;
        }

        private bool IsTaskListCommand(string cleanedInput)
        {
            // This method checks whether the user wants to view existing tasks.
            bool isTaskListCommand =
                cleanedInput.Contains("show tasks", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("view tasks", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("my tasks", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("list tasks", StringComparison.OrdinalIgnoreCase);

            return isTaskListCommand;
        }

        private bool IsReminderListCommand(string cleanedInput)
        {
            // This method checks whether the user wants to view task reminders.
            bool isReminderListCommand =
                cleanedInput.Contains("show reminders", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("view reminders", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("my reminders", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("list reminders", StringComparison.OrdinalIgnoreCase);

            return isReminderListCommand;
        }

        private bool IsQuizStartCommand(string cleanedInput)
        {
            // This method checks whether the user wants to start the quiz using natural language.
            bool isQuizStartCommand =
                cleanedInput.Contains("start quiz", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("start the quiz", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("cybersecurity quiz", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("take quiz", StringComparison.OrdinalIgnoreCase);

            return isQuizStartCommand;
        }

        private bool IsActivityLogCommand(string cleanedInput)
        {
            // This method checks whether the user wants to view the activity log.
            bool isActivityLogCommand =
                cleanedInput.Contains("activity log", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("what have you done", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("recent actions", StringComparison.OrdinalIgnoreCase) ||
                cleanedInput.Contains("show activity", StringComparison.OrdinalIgnoreCase);

            return isActivityLogCommand;
        }

        private NlpCommandResult BuildNotHandledResult()
        {
            // This method is returned when the input is not recognised as a natural language command.
            return new NlpCommandResult(
                false,
                string.Empty,
                false,
                false,
                false);
        }
    }
}