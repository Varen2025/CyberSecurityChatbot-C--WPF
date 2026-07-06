/*
    CODE ATTRIBUTION

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>

    TITLE: List<T> Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1>
*/

using System.Collections.Generic;

namespace PROG6221_POE_P3_ST10481447.Models
{
    public class QuizQuestion
    {
        // This property stores the actual quiz question that will be shown to the user.
        public string QuestionText { get; set; }

        // This property stores the answer options for the question.
        public List<string> Options { get; set; }

        // This property stores the correct option index so the quiz engine can check the answer.
        public int CorrectOptionIndex { get; set; }

        // This property stores a short explanation shown after the user answers.
        public string Explanation { get; set; }

        // This property stores the question type, such as Multiple Choice or True/False.
        public string QuestionType { get; set; }

        public QuizQuestion(
            string questionText,
            List<string> options,
            int correctOptionIndex,
            string explanation,
            string questionType)
        {
            // This constructor stores all information needed for one quiz question.
            QuestionText = questionText;
            Options = options;
            CorrectOptionIndex = correctOptionIndex;
            Explanation = explanation;
            QuestionType = questionType;
        }

        public string GetCorrectAnswerText()
        {
            // This method returns the correct answer text from the options list.
            string correctAnswerText = Options[CorrectOptionIndex];

            return correctAnswerText;
        }
    }
}


