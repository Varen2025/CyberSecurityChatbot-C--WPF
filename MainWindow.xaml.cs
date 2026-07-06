/*
    CODE ATTRIBUTION

    TITLE: Windows Presentation Foundation documentation
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/desktop/wpf/>

    TITLE: WPF Controls
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/>

    TITLE: Routed Events Overview
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview>

    TITLE: StringBuilder Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder>

    TITLE: Task Class
    AUTHOR: Microsoft Learn
    DATE: Accessed 11 May 2026
    AVAILABLE: <https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task>
*/

using PROG6221_POE_P3_ST10481447.Audio;
using PROG6221_POE_P3_ST10481447.Core;
using PROG6221_POE_P3_ST10481447.Models;
using PROG6221_POE_P3_ST10481447.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PROG6221_POE_P3_ST10481447
{
    public partial class MainWindow : Window
    {
        // This field stores the user's saved name and chatbot memory details.
        private readonly UserProfile _userProfile;

        // This field controls the Part 2 cybersecurity response system.
        private readonly ResponseEngine _responseEngine;

        // This field controls the Part 3 cybersecurity task assistant and MySQL task storage.
        private readonly TaskManager _taskManager;

        // This field records recent chatbot actions for the Part 3 activity log.
        private readonly ActivityLogger _activityLogger;

        // This field controls the Part 3 cybersecurity quiz game.
        private readonly QuizEngine _quizEngine;

        // This field detects natural language style commands typed into the chatbot.
        private readonly NlpCommandProcessor _nlpCommandProcessor;

        public MainWindow()
        {
            InitializeComponent();

            // This section creates the user profile and all main logic classes when the window starts.
            _userProfile = new UserProfile("User");
            _responseEngine = new ResponseEngine(_userProfile);
            _taskManager = new TaskManager();
            _activityLogger = new ActivityLogger();
            _quizEngine = new QuizEngine();
            _nlpCommandProcessor = new NlpCommandProcessor(_taskManager, _activityLogger);
        }

        private async void Window_Loaded(object sender, RoutedEventArgs routedEventArgs)
        {
            // This section displays the selected ASCII art inside the WPF sidebar.
            AsciiTextBlock.Text = BuildAsciiArt();

            // This section hides quiz answer buttons until the quiz starts.
            SetQuizAnswerButtonsEnabled(false);

            // This section places the main starting message at the top of the chat area.
            AddBotMessage(
                "Before we begin, please enter your name on the left and click Save Name. " +
                "You can ask about cybersecurity topics, add tasks, start the quiz or view the activity log.");

            // This section tells the user whether the MySQL database connection is working.
            if (_taskManager.IsDatabaseAvailable())
            {
                AddBotMessage(
                    "MySQL task database connected successfully. " +
                    "Cybersecurity tasks will be saved and loaded from the database.");

                _activityLogger.AddActivity(
                    "Database",
                    "MySQL task database connected successfully.");
            }
            else
            {
                AddBotMessage(_taskManager.GetDatabaseStatusMessage());

                _activityLogger.AddActivity(
                    "Database",
                    "MySQL task database connection failed.");
            }

            // This section records that the final POE application was opened.
            _activityLogger.AddActivity(
                "Application",
                "Final POE Part 3 application launched.");

            // This section plays the voice greeting without freezing the WPF interface.
            string greetingResult = await Task.Run(
                delegate
                {
                    string result = AudioPlayer.PlayGreeting();
                    return result;
                });

            if (!string.IsNullOrWhiteSpace(greetingResult))
            {
                AddBotMessage(greetingResult);

                _activityLogger.AddActivity(
                    "Audio",
                    "Voice greeting could not play or returned a message.");
            }
            else
            {
                _activityLogger.AddActivity(
                    "Audio",
                    "Voice greeting played successfully.");
            }

            UpdateMemoryDisplay();
            UpdateTaskListDisplay();
            UpdateActivityLogDisplay();
            UserNameTextBox.Focus();
        }

        private string BuildAsciiArt()
        {
            // This method combines the ASCII art arrays from AsciiArt.cs into one display string.
            StringBuilder asciiBuilder = new StringBuilder();

            foreach (string line in AsciiArt.BotNameBanner)
            {
                asciiBuilder.AppendLine(line);
            }

            asciiBuilder.AppendLine();

            foreach (string line in AsciiArt.BotSubBanner)
            {
                asciiBuilder.AppendLine(line);
            }

            asciiBuilder.AppendLine();
            asciiBuilder.AppendLine(AsciiArt.BotName);
            asciiBuilder.AppendLine(AsciiArt.BotType);
            asciiBuilder.AppendLine(AsciiArt.BotSlogan);

            string completedAsciiArt = asciiBuilder.ToString();

            return completedAsciiArt;
        }

        private void SaveNameButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            string sanitisedName;
            string errorMessage;

            // This section validates the user's name before storing it in the user profile.
            bool isValidName = InputValidator.TryValidateName(
                UserNameTextBox.Text,
                out sanitisedName,
                out errorMessage);

            if (!isValidName)
            {
                AddBotMessage(errorMessage);
                return;
            }

            _userProfile.Name = sanitisedName;

            AddBotMessage(
                "Welcome, " + _userProfile.Name + "! I will use your name to personalise your cybersecurity tips. " +
                "You can now type a question, create a task, start the quiz or use the activity log.");

            _activityLogger.AddActivity(
                "Profile",
                "User saved their name as " + _userProfile.Name + ".");

            UpdateMemoryDisplay();
            UpdateActivityLogDisplay();
            UserInputTextBox.Focus();
        }

        private void SendButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This event handler runs when the user clicks the Send button.
            ProcessUserInput();
        }

        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs keyEventArgs)
        {
            // This section lets the user press Enter instead of clicking the Send button.
            if (keyEventArgs.Key == Key.Enter)
            {
                ProcessUserInput();
                keyEventArgs.Handled = true;
            }
        }

        private void ProcessUserInput()
        {
            // This method processes typed chatbot messages and natural language style commands.
            string userInput = UserInputTextBox.Text;

            if (!InputValidator.IsValidInput(userInput))
            {
                AddBotMessage("Please type a cybersecurity question or command before pressing Send.");
                return;
            }

            UserInputTextBox.Clear();
            AddUserMessage(userInput);

            // This section checks whether the input is a Part 3 natural language command first.
            NlpCommandResult commandResult = _nlpCommandProcessor.ProcessCommand(userInput);

            if (commandResult.WasCommandHandled)
            {
                AddBotMessage(commandResult.ResponseMessage);

                if (commandResult.ShouldStartQuiz)
                {
                    MainFeatureTabControl.SelectedItem = QuizTabItem;
                    StartQuizFromApplication(false);
                }

                if (commandResult.ShouldRefreshTasks)
                {
                    UpdateTaskListDisplay();
                }

                if (commandResult.ShouldRefreshActivityLog)
                {
                    UpdateActivityLogDisplay();
                }

                return;
            }

            // This section sends normal cybersecurity questions to the Part 2 response engine.
            string response = _responseEngine.GetResponse(userInput);

            if (response == ResponseEngine.ExitSentinel)
            {
                AddBotMessage(
                    "Thank you for using CyberSecurity ChatBot, " + _userProfile.Name + ". " +
                    "Stay alert, stay safe and remember to think before you click.");

                _activityLogger.AddActivity(
                    "Chat",
                    "User ended the chatbot conversation.");

                UpdateActivityLogDisplay();
                return;
            }

            AddBotMessage(response);

            _activityLogger.AddActivity(
                "Chat",
                "User asked a cybersecurity question or continued a conversation.");

            UpdateMemoryDisplay();
            UpdateActivityLogDisplay();
        }

        private void QuickTopicButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            Button? clickedButton = sender as Button;

            if (clickedButton == null)
            {
                return;
            }

            if (clickedButton.Tag == null)
            {
                return;
            }

            string selectedTopic = string.Empty;
            string? selectedTopicText = clickedButton.Tag.ToString();

            if (!string.IsNullOrWhiteSpace(selectedTopicText))
            {
                selectedTopic = selectedTopicText;
            }

            // This section sends the selected quick topic to the chatbot as a normal user message.
            UserInputTextBox.Text = "Tell me about " + selectedTopic;
            ProcessUserInput();
        }

        private async void ReplayGreetingButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            AddBotMessage("Replaying the voice greeting now.");

            // This section lets the user replay the voice greeting from the GUI.
            string greetingResult = await Task.Run(
                delegate
                {
                    string result = AudioPlayer.PlayGreeting();
                    return result;
                });

            if (!string.IsNullOrWhiteSpace(greetingResult))
            {
                AddBotMessage(greetingResult);
            }

            _activityLogger.AddActivity(
                "Audio",
                "User replayed the voice greeting.");

            UpdateActivityLogDisplay();
        }

        private void ClearChatButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            ChatPanel.Children.Clear();

            AddBotMessage(
                "The chat has been cleared. You can continue asking cybersecurity questions, " +
                "and I will still remember your saved profile details during this session.");

            _activityLogger.AddActivity(
                "Chat",
                "User cleared the visible chat conversation.");

            UpdateMemoryDisplay();
            UpdateActivityLogDisplay();
            UserInputTextBox.Focus();
        }

        private void OpenTasksButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method opens the task assistant tab from the left sidebar.
            MainFeatureTabControl.SelectedItem = TasksTabItem;
        }

        private void OpenQuizButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method opens the quiz tab from the left sidebar.
            MainFeatureTabControl.SelectedItem = QuizTabItem;
        }

        private void OpenActivityLogButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method opens the activity log tab from the left sidebar.
            MainFeatureTabControl.SelectedItem = ActivityLogTabItem;
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method adds a cybersecurity task from the task assistant tab and stores it in MySQL.
            string taskTitle = TaskTitleTextBox.Text;
            string taskDescription = TaskDescriptionTextBox.Text;
            DateTime? reminderDate = TaskReminderDatePicker.SelectedDate;

            if (string.IsNullOrWhiteSpace(taskTitle))
            {
                AddBotMessage("Please enter a task title before adding the cybersecurity task.");
                MainFeatureTabControl.SelectedItem = ChatTabItem;
                return;
            }

            try
            {
                CyberTask newCyberTask = _taskManager.AddTask(
                    taskTitle,
                    taskDescription,
                    reminderDate);

                AddBotMessage(
                    "Task added successfully to MySQL:\n" +
                    newCyberTask.GetDisplayText());

                _activityLogger.AddActivity(
                    "Task",
                    "Added task to MySQL: " + newCyberTask.Title + ".");

                if (reminderDate.HasValue)
                {
                    _activityLogger.AddActivity(
                        "Reminder",
                        "Reminder saved in MySQL for task '" + newCyberTask.Title + "' on " + newCyberTask.GetReminderText() + ".");
                }

                TaskTitleTextBox.Clear();
                TaskDescriptionTextBox.Clear();
                TaskReminderDatePicker.SelectedDate = null;

                UpdateTaskListDisplay();
                UpdateActivityLogDisplay();
            }
            catch (Exception exception)
            {
                AddBotMessage(
                    "The task could not be saved because the MySQL database is not available. " +
                    exception.Message);

                _activityLogger.AddActivity(
                    "Database",
                    "Task could not be saved because MySQL was not available.");

                UpdateActivityLogDisplay();
            }
        }

        private void CompleteTaskButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method marks the selected cybersecurity task as completed in MySQL.
            CyberTask? selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                AddBotMessage("Please select a task before marking it as complete.");
                MainFeatureTabControl.SelectedItem = ChatTabItem;
                return;
            }

            bool taskWasCompleted = _taskManager.TryCompleteTask(
                selectedTask.TaskId,
                out CyberTask? completedTask);

            if (!taskWasCompleted || completedTask == null)
            {
                AddBotMessage("The selected task could not be found in the MySQL database.");
                return;
            }

            AddBotMessage("Task completed in MySQL: " + completedTask.Title);

            _activityLogger.AddActivity(
                "Task",
                "Marked task as complete in MySQL: " + completedTask.Title + ".");

            UpdateTaskListDisplay();
            UpdateActivityLogDisplay();
        }

        private void ReopenTaskButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method moves a completed task back to pending in MySQL.
            CyberTask? selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                AddBotMessage("Please select a task before reopening it.");
                MainFeatureTabControl.SelectedItem = ChatTabItem;
                return;
            }

            bool taskWasReopened = _taskManager.TryReopenTask(
                selectedTask.TaskId,
                out CyberTask? reopenedTask);

            if (!taskWasReopened || reopenedTask == null)
            {
                AddBotMessage("The selected task could not be found in the MySQL database.");
                return;
            }

            AddBotMessage("Task reopened in MySQL: " + reopenedTask.Title);

            _activityLogger.AddActivity(
                "Task",
                "Reopened task in MySQL: " + reopenedTask.Title + ".");

            UpdateTaskListDisplay();
            UpdateActivityLogDisplay();
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method deletes the selected cybersecurity task from MySQL.
            CyberTask? selectedTask = GetSelectedTask();

            if (selectedTask == null)
            {
                AddBotMessage("Please select a task before deleting it.");
                MainFeatureTabControl.SelectedItem = ChatTabItem;
                return;
            }

            bool taskWasDeleted = _taskManager.TryDeleteTask(
                selectedTask.TaskId,
                out CyberTask? deletedTask);

            if (!taskWasDeleted || deletedTask == null)
            {
                AddBotMessage("The selected task could not be found in the MySQL database.");
                return;
            }

            AddBotMessage("Task deleted from MySQL: " + deletedTask.Title);

            _activityLogger.AddActivity(
                "Task",
                "Deleted task from MySQL: " + deletedTask.Title + ".");

            UpdateTaskListDisplay();
            UpdateActivityLogDisplay();
        }

        private void ShowTaskSummaryButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method displays all MySQL tasks in the chatbot conversation area.
            string taskSummary = _taskManager.BuildTaskSummaryText();

            AddBotMessage(taskSummary);

            _activityLogger.AddActivity(
                "Task",
                "Displayed MySQL task summary in chat.");

            MainFeatureTabControl.SelectedItem = ChatTabItem;
            UpdateActivityLogDisplay();
        }

        private CyberTask? GetSelectedTask()
        {
            // This helper method safely reads the selected task from the task list box.
            CyberTask? selectedTask = TaskListBox.SelectedItem as CyberTask;

            return selectedTask;
        }

        private void UpdateTaskListDisplay()
        {
            // This method refreshes the task list shown in the Task Assistant tab using tasks loaded from MySQL.
            List<CyberTask> allCyberTasks = _taskManager.GetAllTasks();

            TaskListBox.ItemsSource = null;
            TaskListBox.ItemsSource = allCyberTasks;
        }

        private void StartQuizButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method starts the quiz when the user clicks Start Quiz.
            StartQuizFromApplication(true);
        }

        private void StartQuizFromApplication(bool shouldLogActivity)
        {
            // This method resets the quiz engine and displays the first question.
            _quizEngine.StartQuiz();

            QuizFeedbackTextBlock.Text = string.Empty;

            DisplayCurrentQuizQuestion();

            if (shouldLogActivity)
            {
                _activityLogger.AddActivity(
                    "Quiz",
                    "User started the cybersecurity quiz.");
            }

            UpdateActivityLogDisplay();
        }

        private void DisplayCurrentQuizQuestion()
        {
            // This method displays the current quiz question and its answer options.
            QuizQuestion? currentQuestion = _quizEngine.GetCurrentQuestion();

            if (currentQuestion == null)
            {
                QuizQuestionTextBlock.Text = "Click Start Quiz to begin.";
                QuizStatusTextBlock.Text = "The quiz is not currently active.";
                QuizScoreTextBlock.Text = "Score: " + _quizEngine.GetCurrentScore();
                SetQuizAnswerButtonsEnabled(false);
                return;
            }

            QuizStatusTextBlock.Text =
                "Question " +
                _quizEngine.GetCurrentQuestionNumber() +
                " of " +
                _quizEngine.GetTotalQuestionCount() +
                " | Type: " +
                currentQuestion.QuestionType;

            QuizQuestionTextBlock.Text = currentQuestion.QuestionText;

            SetQuizOptionButton(QuizOptionOneButton, currentQuestion, 0);
            SetQuizOptionButton(QuizOptionTwoButton, currentQuestion, 1);
            SetQuizOptionButton(QuizOptionThreeButton, currentQuestion, 2);
            SetQuizOptionButton(QuizOptionFourButton, currentQuestion, 3);

            QuizScoreTextBlock.Text =
                "Score: " +
                _quizEngine.GetCurrentScore() +
                " / " +
                _quizEngine.GetTotalQuestionCount();
        }

        private void SetQuizOptionButton(Button optionButton, QuizQuestion currentQuestion, int optionIndex)
        {
            // This method updates one quiz option button based on the current question.
            if (optionIndex < currentQuestion.Options.Count)
            {
                optionButton.Content = currentQuestion.Options[optionIndex];
                optionButton.Visibility = Visibility.Visible;
                optionButton.IsEnabled = true;
            }
            else
            {
                optionButton.Content = string.Empty;
                optionButton.Visibility = Visibility.Collapsed;
                optionButton.IsEnabled = false;
            }
        }

        private void SetQuizAnswerButtonsEnabled(bool buttonsShouldBeEnabled)
        {
            // This method enables or disables all quiz answer buttons together.
            QuizOptionOneButton.IsEnabled = buttonsShouldBeEnabled;
            QuizOptionTwoButton.IsEnabled = buttonsShouldBeEnabled;
            QuizOptionThreeButton.IsEnabled = buttonsShouldBeEnabled;
            QuizOptionFourButton.IsEnabled = buttonsShouldBeEnabled;
        }

        private void QuizAnswerButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method checks the selected quiz answer and displays immediate feedback.
            Button? selectedAnswerButton = sender as Button;

            if (selectedAnswerButton == null || selectedAnswerButton.Tag == null)
            {
                return;
            }

            string? selectedIndexText = selectedAnswerButton.Tag.ToString();

            if (string.IsNullOrWhiteSpace(selectedIndexText))
            {
                return;
            }

            int selectedOptionIndex = Convert.ToInt32(selectedIndexText);

            QuizAnswerResult answerResult = _quizEngine.SubmitAnswer(selectedOptionIndex);

            QuizFeedbackTextBlock.Text = answerResult.FeedbackMessage;

            _activityLogger.AddActivity(
                "Quiz",
                "Answered a quiz question. Current score: " +
                answerResult.CurrentScore +
                " out of " +
                answerResult.TotalQuestions +
                ".");

            if (answerResult.IsQuizComplete)
            {
                QuizStatusTextBlock.Text = "Quiz complete.";
                QuizQuestionTextBlock.Text = "You have completed the cybersecurity quiz.";
                SetQuizAnswerButtonsEnabled(false);

                AddBotMessage(answerResult.FeedbackMessage);

                _activityLogger.AddActivity(
                    "Quiz",
                    "Quiz completed with a score of " +
                    answerResult.CurrentScore +
                    " out of " +
                    answerResult.TotalQuestions +
                    ".");
            }
            else
            {
                DisplayCurrentQuizQuestion();
            }

            QuizScoreTextBlock.Text =
                "Score: " +
                answerResult.CurrentScore +
                " / " +
                answerResult.TotalQuestions;

            UpdateActivityLogDisplay();
        }

        private void ShowActivityLogButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method displays the activity log inside the chat tab.
            string activityLogText = _activityLogger.BuildActivityLogText();

            AddBotMessage(activityLogText);

            _activityLogger.AddActivity(
                "Activity Log",
                "Displayed activity log in chat.");

            MainFeatureTabControl.SelectedItem = ChatTabItem;
            UpdateActivityLogDisplay();
        }

        private void ClearActivityLogButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            // This method clears the activity log and records the reset as a new action.
            _activityLogger.ClearActivities();

            _activityLogger.AddActivity(
                "Activity Log",
                "Activity log was cleared.");

            UpdateActivityLogDisplay();

            AddBotMessage("The activity log has been cleared.");
            MainFeatureTabControl.SelectedItem = ChatTabItem;
        }

        private void UpdateActivityLogDisplay()
        {
            // This method refreshes the activity log list shown in the Activity Log tab.
            List<ActivityLogEntry> recentActivities = _activityLogger.GetRecentActivities();

            ActivityLogListBox.ItemsSource = null;
            ActivityLogListBox.ItemsSource = recentActivities;
        }

        private void AddUserMessage(string message)
        {
            // This method displays a user message bubble in the chat panel.
            AddChatBubble(_userProfile.Name, message, false);
        }

        private void AddBotMessage(string message)
        {
            // This method displays a chatbot message bubble in the chat panel.
            AddChatBubble("CyberSecurity ChatBot", message, true);
        }

        private void AddChatBubble(string senderName, string message, bool isBot)
        {
            // This method builds a styled chat bubble for each user or chatbot message.
            Border bubbleBorder = new Border();
            bubbleBorder.Padding = new Thickness(16);
            bubbleBorder.Margin = new Thickness(0, 0, 0, 14);
            bubbleBorder.CornerRadius = new CornerRadius(18);
            bubbleBorder.MaxWidth = 820;
            bubbleBorder.BorderThickness = new Thickness(1);

            if (isBot)
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Left;
                bubbleBorder.Background = new SolidColorBrush(Color.FromRgb(18, 38, 61));
                bubbleBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(36, 66, 95));
            }
            else
            {
                bubbleBorder.HorizontalAlignment = HorizontalAlignment.Right;
                bubbleBorder.Background = new SolidColorBrush(Color.FromRgb(27, 143, 114));
                bubbleBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(56, 211, 159));
            }

            StackPanel messagePanel = new StackPanel();

            TextBlock senderBlock = new TextBlock();
            senderBlock.Text = senderName;
            senderBlock.FontWeight = FontWeights.Bold;
            senderBlock.FontSize = 13;
            senderBlock.Margin = new Thickness(0, 0, 0, 6);

            if (isBot)
            {
                senderBlock.Foreground = new SolidColorBrush(Color.FromRgb(56, 211, 159));
            }
            else
            {
                senderBlock.Foreground = new SolidColorBrush(Color.FromRgb(7, 17, 31));
            }

            TextBlock messageBlock = new TextBlock();
            messageBlock.Text = message;
            messageBlock.TextWrapping = TextWrapping.Wrap;
            messageBlock.FontSize = 14;
            messageBlock.LineHeight = 22;
            messageBlock.Foreground = new SolidColorBrush(Color.FromRgb(244, 247, 251));

            messagePanel.Children.Add(senderBlock);
            messagePanel.Children.Add(messageBlock);

            bubbleBorder.Child = messagePanel;
            ChatPanel.Children.Add(bubbleBorder);

            ChatScrollViewer.ScrollToEnd();
        }

        private void UpdateMemoryDisplay()
        {
            // This method updates the memory display in the left sidebar.
            string favouriteTopic;

            if (string.IsNullOrWhiteSpace(_userProfile.FavouriteTopic))
            {
                favouriteTopic = "No favourite topic remembered yet.";
            }
            else
            {
                favouriteTopic = "Favourite topic remembered: " + _userProfile.FavouriteTopic;
            }

            string lastTopic;

            if (string.IsNullOrWhiteSpace(_userProfile.LastTopic))
            {
                lastTopic = "No previous topic yet.";
            }
            else
            {
                lastTopic = "Last discussed topic: " + _userProfile.LastTopic;
            }

            MemoryTextBlock.Text =
                "Name: " +
                _userProfile.Name +
                "\n" +
                favouriteTopic +
                "\n" +
                lastTopic;
        }
    }
}