
/*
    CODE ATTRIBUTION

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>
*/

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class QuizAnswerResult
    {
        // This property stores whether the user's selected answer was correct.
        public bool IsCorrect { get; set; }

        // This property stores feedback that will be displayed after the answer is checked.
        public string FeedbackMessage { get; set; }

        // This property stores the current quiz score after the answer is checked.
        public int CurrentScore { get; set; }

        // This property stores the total number of questions in the quiz.
        public int TotalQuestions { get; set; }

        // This property stores whether the quiz has reached the final question.
        public bool IsQuizComplete { get; set; }

        public QuizAnswerResult(
            bool isCorrect,
            string feedbackMessage,
            int currentScore,
            int totalQuestions,
            bool isQuizComplete)
        {
            // This constructor stores the result of one answered quiz question.
            IsCorrect = isCorrect;
            FeedbackMessage = feedbackMessage;
            CurrentScore = currentScore;
            TotalQuestions = totalQuestions;
            IsQuizComplete = isQuizComplete;
        }
    }
}



