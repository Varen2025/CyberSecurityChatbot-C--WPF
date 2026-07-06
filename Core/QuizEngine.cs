
/*
    CODE ATTRIBUTION

    TITLE: List<T> Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1>

    TITLE: C# Classes and Objects
    AUTHOR: W3Schools
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://www.w3schools.com/cs/cs_classes.php>
*/

using PROG6221_POE_P3_ST10481447.Models;
using System.Collections.Generic;

namespace PROG6221_POE_P3_ST10481447.Core
{
    public class QuizEngine
    {
        // This list stores all quiz questions for the cybersecurity quiz.
        private readonly List<QuizQuestion> _quizQuestions;

        // This field stores the current question number during the quiz.
        private int _currentQuestionIndex;

        // This field stores the user's current score.
        private int _currentScore;

        // This field stores whether the quiz is currently active.
        private bool _quizIsActive;

        public QuizEngine()
        {
            // This constructor prepares the quiz questions when the quiz engine is created.
            _quizQuestions = BuildQuizQuestions();

            // This section sets the quiz to its starting state.
            _currentQuestionIndex = 0;
            _currentScore = 0;
            _quizIsActive = false;
        }

        public void StartQuiz()
        {
            // This method resets and starts the quiz from the first question.
            _currentQuestionIndex = 0;
            _currentScore = 0;
            _quizIsActive = true;
        }

        public QuizQuestion? GetCurrentQuestion()
        {
            // This method returns the current question if the quiz is active and not complete.
            if (!_quizIsActive)
            {
                return null;
            }

            if (_currentQuestionIndex >= _quizQuestions.Count)
            {
                return null;
            }

            QuizQuestion currentQuestion = _quizQuestions[_currentQuestionIndex];

            return currentQuestion;
        }

        public QuizAnswerResult SubmitAnswer(int selectedOptionIndex)
        {
            // This method checks the user's selected answer and updates the quiz score.
            QuizQuestion? currentQuestion = GetCurrentQuestion();

            if (currentQuestion == null)
            {
                return new QuizAnswerResult(
                    false,
                    "The quiz is not currently active. Please start the quiz first.",
                    _currentScore,
                    _quizQuestions.Count,
                    true);
            }

            bool answerIsCorrect = selectedOptionIndex == currentQuestion.CorrectOptionIndex;

            if (answerIsCorrect)
            {
                _currentScore = _currentScore + 1;
            }

            string feedbackMessage = BuildFeedbackMessage(currentQuestion, answerIsCorrect);

            _currentQuestionIndex = _currentQuestionIndex + 1;

            bool quizIsComplete = _currentQuestionIndex >= _quizQuestions.Count;

            if (quizIsComplete)
            {
                _quizIsActive = false;
                feedbackMessage = feedbackMessage + "\n\n" + BuildFinalScoreMessage();
            }

            QuizAnswerResult quizAnswerResult = new QuizAnswerResult(
                answerIsCorrect,
                feedbackMessage,
                _currentScore,
                _quizQuestions.Count,
                quizIsComplete);

            return quizAnswerResult;
        }

        public int GetCurrentQuestionNumber()
        {
            // This method returns the current question number in a user-friendly format.
            int currentQuestionNumber = _currentQuestionIndex + 1;

            return currentQuestionNumber;
        }

        public int GetTotalQuestionCount()
        {
            // This method returns the total number of quiz questions.
            int totalQuestionCount = _quizQuestions.Count;

            return totalQuestionCount;
        }

        public int GetCurrentScore()
        {
            // This method returns the current quiz score.
            return _currentScore;
        }

        public bool IsQuizActive()
        {
            // This method tells the GUI whether the quiz is currently active.
            return _quizIsActive;
        }

        public string BuildFinalScoreMessage()
        {
            // This method creates the final score message once all questions have been answered.
            string scoreMessage =
                "Quiz complete! Your final score is " +
                _currentScore +
                " out of " +
                _quizQuestions.Count +
                ".";

            if (_currentScore >= 10)
            {
                scoreMessage = scoreMessage + "\nExcellent work. You have strong cybersecurity awareness.";
            }
            else if (_currentScore >= 7)
            {
                scoreMessage = scoreMessage + "\nGood attempt. You understand many of the key cybersecurity concepts.";
            }
            else
            {
                scoreMessage = scoreMessage + "\nKeep practising. Review the chatbot topics and try the quiz again.";
            }

            return scoreMessage;
        }

        private string BuildFeedbackMessage(QuizQuestion question, bool answerIsCorrect)
        {
            // This method builds immediate feedback after each answer.
            string feedbackMessage;

            if (answerIsCorrect)
            {
                feedbackMessage = "Correct!";
            }
            else
            {
                feedbackMessage = "Incorrect. The correct answer is: " + question.GetCorrectAnswerText();
            }

            feedbackMessage = feedbackMessage + "\n" + question.Explanation;

            return feedbackMessage;
        }

        private List<QuizQuestion> BuildQuizQuestions()
        {
            // This method builds more than ten cybersecurity questions as required for the final POE.
            List<QuizQuestion> questions = new List<QuizQuestion>();

            questions.Add(
                new QuizQuestion(
                    "What is a strong password?",
                    new List<string>
                    {
                        "Your first name and birth year",
                        "A short word that is easy to remember",
                        "A long unique password or passphrase with mixed characters",
                        "The same password used on every account"
                    },
                    2,
                    "A strong password should be long, unique and difficult to guess.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "True or False: You should use the same password for all accounts.",
                    new List<string>
                    {
                        "True",
                        "False"
                    },
                    1,
                    "Using the same password everywhere is risky because one breach can expose many accounts.",
                    "True/False"));

            questions.Add(
                new QuizQuestion(
                    "What is phishing?",
                    new List<string>
                    {
                        "A safe method for updating passwords",
                        "A trick where attackers pretend to be trusted organisations",
                        "A type of antivirus software",
                        "A backup method"
                    },
                    1,
                    "Phishing messages try to trick users into clicking links or sharing sensitive information.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "Which detail should you never share with someone claiming to be from your bank?",
                    new List<string>
                    {
                        "Your favourite colour",
                        "Your OTP or password",
                        "The bank branch location",
                        "The bank website name"
                    },
                    1,
                    "A bank should never ask you to share your password or OTP.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "True or False: Two-factor authentication adds an extra layer of account protection.",
                    new List<string>
                    {
                        "True",
                        "False"
                    },
                    0,
                    "Two-factor authentication protects accounts by requiring another verification step after the password.",
                    "True/False"));

            questions.Add(
                new QuizQuestion(
                    "What does HTTPS usually indicate?",
                    new List<string>
                    {
                        "The website connection is encrypted",
                        "The website is always owned by the government",
                        "The website has no adverts",
                        "The website cannot ever be fake"
                    },
                    0,
                    "HTTPS means the connection is encrypted, but users must still check that the website is legitimate.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "What is malware?",
                    new List<string>
                    {
                        "A secure password manager",
                        "Software designed to harm, steal or spy",
                        "A browser update",
                        "A privacy law"
                    },
                    1,
                    "Malware is harmful software that can damage systems or steal information.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "True or False: You should install random browser extensions from unknown websites.",
                    new List<string>
                    {
                        "True",
                        "False"
                    },
                    1,
                    "Unknown browser extensions can contain spyware or other malicious code.",
                    "True/False"));

            questions.Add(
                new QuizQuestion(
                    "What is social engineering?",
                    new List<string>
                    {
                        "A method of securing Wi-Fi",
                        "A way attackers manipulate people into giving information",
                        "A type of firewall",
                        "A programming language"
                    },
                    1,
                    "Social engineering targets human behaviour rather than only technical systems.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "Which action is safest when you receive a suspicious link?",
                    new List<string>
                    {
                        "Click it quickly before it expires",
                        "Forward it to everyone",
                        "Check the sender and verify through an official website",
                        "Enter your password to test it"
                    },
                    2,
                    "Suspicious links should be verified before clicking, especially when they ask for login details.",
                    "Multiple Choice"));

            questions.Add(
                new QuizQuestion(
                    "True or False: Public Wi-Fi should be used carefully when accessing sensitive accounts.",
                    new List<string>
                    {
                        "True",
                        "False"
                    },
                    0,
                    "Public Wi-Fi can expose users to risk, especially when sensitive accounts are accessed without protection.",
                    "True/False"));

            questions.Add(
                new QuizQuestion(
                    "What is a good backup habit?",
                    new List<string>
                    {
                        "Keep no backup at all",
                        "Store important files in one safe backup location or cloud service",
                        "Only back up files after malware appears",
                        "Save backups on an unknown USB found in public"
                    },
                    1,
                    "Backups reduce the damage caused by device failure, malware or ransomware.",
                    "Multiple Choice"));

            return questions;
        }
    }
}

