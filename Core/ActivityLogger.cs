/*
    CODE ATTRIBUTION

    TITLE: List<T> Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1>

    TITLE: StringBuilder Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder>
*/

using PROG6221_POE_P3_ST10481447.Models;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_POE_P3_ST10481447.Core
{
    public class ActivityLogger
    {
        // This field controls how many recent activities are kept in memory.
        private const int MaximumActivityEntries = 10;

        // This list stores recent actions completed by the chatbot.
        private readonly List<ActivityLogEntry> _activityLogEntries;

        public ActivityLogger()
        {
            // This constructor creates the activity log list when the application starts.
            _activityLogEntries = new List<ActivityLogEntry>();
        }

        public void AddActivity(string actionType, string description)
        {
            // This method records a new action in the activity log.
            ActivityLogEntry activityLogEntry = new ActivityLogEntry(actionType, description);

            _activityLogEntries.Insert(0, activityLogEntry);

            // This section keeps only the most recent activities so the log stays neat.
            while (_activityLogEntries.Count > MaximumActivityEntries)
            {
                int lastIndex = _activityLogEntries.Count - 1;
                _activityLogEntries.RemoveAt(lastIndex);
            }
        }

        public List<ActivityLogEntry> GetRecentActivities()
        {
            // This method returns a copy of the activity log so other classes cannot directly edit the original list.
            List<ActivityLogEntry> recentActivities = new List<ActivityLogEntry>(_activityLogEntries);

            return recentActivities;
        }

        public string BuildActivityLogText()
        {
            // This method builds a readable text version of the activity log for chatbot responses.
            if (_activityLogEntries.Count == 0)
            {
                return "No activity has been recorded yet.";
            }

            StringBuilder activityLogBuilder = new StringBuilder();

            activityLogBuilder.AppendLine("Here are the most recent chatbot actions:");
            activityLogBuilder.AppendLine();

            foreach (ActivityLogEntry activityLogEntry in _activityLogEntries)
            {
                activityLogBuilder.AppendLine("- " + activityLogEntry.GetDisplayText());
            }

            string completedLogText = activityLogBuilder.ToString();

            return completedLogText;
        }

        public void ClearActivities()
        {
            // This method clears the activity log when the user wants to reset the recorded actions.
            _activityLogEntries.Clear();
        }
    }
}




