
/*
    CODE ATTRIBUTION

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>
*/

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class NlpCommandResult
    {
        // This property stores whether the NLP processor understood and handled the command.
        public bool WasCommandHandled { get; set; }

        // This property stores the message that must be shown to the user.
        public string ResponseMessage { get; set; }

        // This property tells the GUI whether the task list must be refreshed.
        public bool ShouldRefreshTasks { get; set; }

        // This property tells the GUI whether the activity log must be refreshed.
        public bool ShouldRefreshActivityLog { get; set; }

        // This property tells the GUI whether the quiz tab should be opened or started.
        public bool ShouldStartQuiz { get; set; }

        public NlpCommandResult(
            bool wasCommandHandled,
            string responseMessage,
            bool shouldRefreshTasks,
            bool shouldRefreshActivityLog,
            bool shouldStartQuiz)
        {
            // This constructor stores the result of the simulated NLP command processing.
            WasCommandHandled = wasCommandHandled;
            ResponseMessage = responseMessage;
            ShouldRefreshTasks = shouldRefreshTasks;
            ShouldRefreshActivityLog = shouldRefreshActivityLog;
            ShouldStartQuiz = shouldStartQuiz;
        }
    }
}


