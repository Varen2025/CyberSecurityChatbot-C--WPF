# CyberSecurity ChatBot

### PROG6221 - Programming 2A | Final POE Part 3 Submission

<div align="center">

![.NET Version](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-WPF-0078D4?logo=windows)
![Database](https://img.shields.io/badge/Database-MySQL-4479A1?logo=mysql)
![Status](https://img.shields.io/badge/Stage-Final%20POE%20Part%203%20Complete-brightgreen)

</div>

---

## Table of Contents

* [Student Information](#student-information)
* [About the Project](#about-the-project)
* [Demo Video](#demo-video)
* [Screenshots](#screenshots)
* [Project Structure](#project-structure)
* [System Setup](#system-setup)
* [MySQL Database Integration](#mysql-database-integration)
* [Usage Instructions](#usage-instructions)
* [Final POE Part 3 Features](#final-poe-part-3-features)
* [GitHub Version Control, Workflow and Releases](#github-version-control-workflow-and-releases)
* [Known Limitations and Future Improvements](#known-limitations-and-future-improvements)
* [Code Attribution](#code-attribution)

---

## Student Information

| Field          | Details                                                                                 |
| -------------- | --------------------------------------------------------------------------------------- |
| Full Name      | Varen Venketraju                                                                        |
| Student Number | ST10481447                                                                              |
| Module         | PROG6221 - Programming 2A                                                               |
| Submission     | Final POE Part 3 - Windows Presentation Foundation Graphical User Interface Application |

---

## About the Project

CyberSecurity ChatBot is a C# Windows Presentation Foundation desktop application created to improve cybersecurity awareness for everyday users. The chatbot teaches users about safe digital behaviour, including phishing awareness, password safety, online scams, privacy risks, safe browsing, malware, social engineering and two factor authentication.

This is the Final POE Part 3 version of the application. It builds on the previous chatbot work by keeping the original voice greeting, ASCII art branding, input validation, keyword recognition, dynamic responses, memory recall, conversation flow and sentiment detection.

The final version adds the required Part 3 features:

* Task Assistant with reminders
* MySQL database storage for cybersecurity tasks
* Cybersecurity quiz game
* Natural language processing command simulation
* Activity log feature
* Windows Presentation Foundation graphical user interface integration

The final application is designed as one complete desktop system. Users can chat with the bot, manage cybersecurity tasks, store task data in MySQL, set reminder dates, play the quiz, use command-style natural language input and review recent chatbot actions.

---

## Demo Video

A full demonstration of the CyberSecurity ChatBot Final POE Part 3 application has been submitted as a YT Link

**Video Submission:** https://youtu.be/FqoqJzecYCw 

---

## Screenshots

### Windows Presentation Foundation Startup and Chat Screen

![Windows Presentation Foundation Startup Screen](Screenshots/splash-screen-final.png)

---

### Task Assistant Screen

![Task Assistant Screenshot](Screenshots/task-assistant.png)

---

### Cybersecurity Quiz Game Screen

![Quiz Game Screenshot](Screenshots/quiz-game.png)

---

### Activity Log Screen

![Activity Log Screenshot](Screenshots/activity-log.png)

---

### MySQL Task Database Evidence

![MySQL Task Database Screenshot](Screenshots/mysql-task-database.png)

This screenshot shows the `cybersecurity_chatbot_db` database and the `CyberTasks` table in MySQL Workbench. It provides evidence that a cybersecurity task created in the Windows Presentation Foundation application was saved to the MySQL database with a task ID, title, description, reminder date and completion status.

---

### GitHub Actions Build Pipeline

![GitHub Actions Build Pipeline Screenshot](Screenshots/ci-pipeline.png)

The GitHub Actions build pipeline runs automatically on pushes and pull requests to `main` or `master`. It restores the project dependencies, builds the Windows Presentation Foundation project in Release configuration and confirms that the application compiles successfully.

---

## Project Structure

```text
PROG6221_POE_P3_ST10481447/
│
├── Audio/
│   └── AudioPlayer.cs
│
├── Core/
│   ├── ActivityLogger.cs
│   ├── InputValidator.cs
│   ├── NlpCommandProcessor.cs
│   ├── QuizEngine.cs
│   ├── ResponseEngine.cs
│   └── TaskManager.cs
│
├── Data/
│   ├── DatabaseConnection.cs
│   └── TaskRepository.cs
│
├── Database/
│   └── cybersecurity_tasks.sql
│
├── Models/
│   ├── ActivityLogEntry.cs
│   ├── CyberTask.cs
│   ├── NlpCommandResult.cs
│   ├── QuizAnswerResult.cs
│   ├── QuizQuestion.cs
│   └── UserProfile.cs
│
├── UI/
│   └── AsciiArt.cs
│
├── Resources/
│   └── greeting.wav
│
├── Screenshots/
│   ├── splash-screen-final.png
│   ├── task-assistant.png
│   ├── quiz-game.png
│   ├── activity-log.png
│   ├── mysql-task-database.png
│   └── ci-pipeline.png
│
├── .github/
│   └── workflows/
│       └── dotnet-desktop.yml
│
├── App.xaml
├── App.xaml.cs
├── AssemblyInfo.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── PROG6221_POE_P3_ST10481447.csproj
└── README.md
```

---

## System Setup

This section explains how to set up and run the application from a clean environment.

---

### Step 1 - Install the .NET 8 Software Development Kit

1. Go to the official Microsoft .NET download page.
2. Download the .NET 8 Software Development Kit for Windows x64.
3. Run the installer and follow the setup prompts.
4. Open Command Prompt or PowerShell.
5. Verify the installation:

```bash
dotnet --version
```

You should see a version beginning with `8.0`.

---

### Step 2 - Install Visual Studio 2022

1. Download Visual Studio 2022 Community.
2. During installation, select the `.NET desktop development` workload.
3. Complete the installation.
4. Open Visual Studio after installation.

---

### Step 3 - Install Git

1. Download and install Git for Windows.
2. Open Command Prompt or PowerShell.
3. Verify the installation:

```bash
git --version
```

---

### Step 4 - Install MySQL Server and MySQL Workbench

1. Install MySQL Installer for Windows.
2. Select MySQL Server and MySQL Workbench.
3. Complete the MySQL setup.
4. Remember the MySQL `root` password selected during installation.
5. Open MySQL Workbench.
6. Connect to `Local instance MySQL80`.

MySQL must be running before the application is started because the Task Assistant stores and manages tasks in the MySQL database.

---

### Step 5 - Clone the Repository

Open Command Prompt or PowerShell and run:

```bash
git clone https://github.com/EMKNDN/prog6221-g2-2026-poe-Varen2025.git
cd prog6221-g2-2026-poe-Varen2025
```

If the repository link changes, replace the clone link with the correct GitHub repository link.

---

### Step 6 - Restore Dependencies

```bash
dotnet restore
```

The project uses the `MySql.Data` NuGet package for MySQL database access.

---

### Step 7 - Build the Project

```bash
dotnet build --configuration Release
```

You should see:

```text
Build succeeded.
```

---

### Step 8 - Run the Application

```bash
dotnet run --project PROG6221_POE_P3_ST10481447.csproj
```

The application plays a WAV greeting when it launches. Make sure `greeting.wav` is inside the `Resources` folder and that the project file copies it to the output directory.

---

### Optional - Open in Visual Studio

1. Open Visual Studio 2022.
2. Click `Open a project or solution`.
3. Navigate to the cloned repository folder.
4. Open `PROG6221_POE_P3_ST10481447.csproj` or the solution file.
5. Restore NuGet packages if Visual Studio prompts you.
6. Press `F5` to run the application with debugging.

---

## MySQL Database Integration

The Final POE Part 3 version includes MySQL database integration for the Task Assistant feature. Cybersecurity tasks are no longer stored only in memory during the current application session. The application now uses a MySQL database named `cybersecurity_chatbot_db` and a table named `CyberTasks`.

The `CyberTasks` table stores:

* Task ID
* Task title
* Task description
* Optional reminder date
* Completion status
* Created date
* Completed date

The Task Assistant synchronises task actions between the Windows Presentation Foundation interface and MySQL. When a user adds, views, completes, reopens or deletes a task, the action is reflected in the MySQL database.

---

### MySQL Database Files

```text
Database/
└── cybersecurity_tasks.sql
```

```text
Data/
├── DatabaseConnection.cs
└── TaskRepository.cs
```

---

### Database Table Script

```sql
/*
    DATABASE SCRIPT FOR PROG6221 FINAL POE PART 3

    This script creates the MySQL database and table used by the
    CyberSecurity ChatBot Task Assistant.

    The Task Assistant stores:
    - Task title
    - Task description
    - Optional reminder date
    - Completion status
    - Date created
    - Date completed
*/

CREATE DATABASE IF NOT EXISTS cybersecurity_chatbot_db;

USE cybersecurity_chatbot_db;

CREATE TABLE IF NOT EXISTS CyberTasks
(
    TaskId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    ReminderDate DATETIME NULL,
    IsCompleted BOOLEAN NOT NULL DEFAULT FALSE,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CompletedDate DATETIME NULL
);
```

---

### MySQL Setup Instructions

1. Open MySQL Workbench.
2. Open the local connection named `Local instance MySQL80`.
3. Open a new SQL query tab.
4. Paste the contents of `Database/cybersecurity_tasks.sql`.
5. Click the yellow lightning bolt button to run the script.
6. Refresh the schemas panel.
7. Confirm that the database `cybersecurity_chatbot_db` appears.
8. Open `cybersecurity_chatbot_db`.
9. Open the `Tables` section.
10. Confirm that the `CyberTasks` table appears.

---

### Visual Studio Database Connection Setup

The database connection is controlled inside:

```text
Data/DatabaseConnection.cs
```

The default connection settings are:

```csharp
private const string ServerName = "localhost";
private const uint ServerPort = 3306;
private const string UserName = "root";
private const string Password = "";
public const string DatabaseName = "cybersecurity_chatbot_db";
```

If the local MySQL root account uses a password, update the password line:

```csharp
private const string Password = "your_mysql_password";
```

MySQL must be running before the Windows Presentation Foundation application is started. If MySQL is not running, the chatbot will show a database connection message in the chat area.

---

### MySQL Testing Query

After adding a task in the Windows Presentation Foundation application, run this query in MySQL Workbench:

```sql
USE cybersecurity_chatbot_db;

SELECT * FROM CyberTasks;
```

The saved task should appear in the result grid. If the task is marked as complete, the `IsCompleted` value should change to `1` and the `CompletedDate` field should contain a date and time. If the task is deleted from the application, it should no longer appear in the table.

---

### MySQL Screenshot Evidence

The screenshot below shows the task saved inside the MySQL database.

![MySQL Task Database Screenshot](Screenshots/mysql-task-database.png)

The result grid shows that the WPF Task Assistant successfully inserted the task into the `CyberTasks` table. The task includes the title `Update my password`, a cybersecurity-related description, a reminder date and a pending completion status.

---

## Usage Instructions

Once the application launches, enter your name in the User Profile textbox on the left and click `Save Name`. The chatbot will use the saved name to personalise responses.

The main interface includes:

* Chat
* Task Assistant
* Quiz Game
* Activity Log

---

### Chatbot Cybersecurity Questions

The chatbot supports cybersecurity questions through keyword recognition and dynamic responses.

#### Password Safety

```text
tell me about password safety
how do i create a strong password
what makes a good password
give me another tip
```

#### Phishing Awareness

```text
what is phishing
give me a phishing tip
how do i spot a fake email
tell me more
```

#### Online Scams

```text
i am worried about online scams
how do i avoid scams
what is an otp scam
give me another tip
```

#### Privacy and POPIA

```text
i am interested in privacy
tell me about privacy
how do i protect my personal information
what do you remember about me
```

#### Safe Browsing

```text
how do i browse safely
is this website safe
what should i check before clicking a link
tell me more
```

#### Two Factor Authentication

```text
what is two factor authentication
how does two factor authentication help
why should i use an authenticator application
give me another tip
```

#### Malware and Ransomware

```text
what is malware
how do i protect against ransomware
my computer might have a virus
tell me more
```

#### Social Engineering

```text
what is social engineering
how do attackers manipulate people
how do i verify someone safely
give me another tip
```

#### General Interaction

```text
how are you
what is your purpose
what can i ask you about
help
```

#### Exit the Conversation

```text
exit
quit
bye
```

---

### Task Assistant

The Task Assistant tab allows users to create cybersecurity-related tasks. Each task can have:

* A task title
* A task description
* An optional reminder date
* A pending or completed status

Example task titles:

```text
Enable two factor authentication on my email account
Update my banking password
Review my privacy settings
Back up important files
Check my social media permissions
```

The user can:

* Add a new task
* Set a reminder date
* Mark a task as complete
* Reopen a completed task
* Delete a task
* Show the task summary in the chat

The tasks are stored in the MySQL `CyberTasks` table.

---

### Natural Language Processing Command Simulation

The chatbot simulates natural language processing by recognising command-style phrases typed into the main chat box.

Example commands:

```text
add a task to enable two factor authentication tomorrow
add a task to update my password next week
remind me to review privacy settings tomorrow
show tasks
view tasks
show reminders
complete task 1
delete task 1
start quiz
show activity log
what have you done for me
recent actions
```

The command processor checks the message and decides whether the user wants to add a task, view tasks, view reminders, complete a task, delete a task, start the quiz or view the activity log.

---

### Cybersecurity Quiz Game

The Quiz Game tab allows users to test their cybersecurity knowledge.

The quiz includes:

* More than 10 cybersecurity questions
* Multiple choice questions
* True or false questions
* One question displayed at a time
* Immediate feedback after each answer
* Final score at the end of the quiz

The quiz covers:

```text
password safety
phishing
online scams
two factor authentication
safe browsing
malware
social engineering
public Wi-Fi safety
backups
```

---

### Activity Log

The Activity Log tab records recent chatbot actions.

The activity log records actions such as:

* Application launch
* Voice greeting playback
* MySQL database connection status
* Name saved
* Task added
* Task completed
* Task reopened
* Task deleted
* Reminder set
* Quiz started
* Quiz question answered
* Quiz completed
* Natural language processing command handled
* Activity log viewed

The activity log keeps the most recent actions so the user can see what the chatbot has done during the current session.

---

## Final POE Part 3 Features

* **Windows Presentation Foundation graphical user interface**
  The final application runs as a graphical desktop application and does not use a console interface.

* **Voice greeting retained**
  The application plays the original WAV voice greeting when the program starts.

* **ASCII art retained**
  The cybersecurity ASCII art is displayed inside the graphical user interface sidebar.

* **User profile input**
  The user can enter and save a name for personalised chatbot responses.

* **Keyword recognition**
  The chatbot recognises cybersecurity topics such as passwords, phishing, scams, privacy, safe browsing, two factor authentication, malware and social engineering.

* **Random responses**
  The chatbot uses different stored responses so repeated cybersecurity questions feel more natural.

* **Conversation flow**
  The chatbot can continue the previous topic when the user types phrases such as `tell me more`, `give me another tip` or `explain more`.

* **Memory and recall**
  The chatbot remembers the user's name, favourite cybersecurity topic and last discussed topic during the session.

* **Sentiment detection**
  The chatbot detects simple user emotions such as worried, curious and frustrated, then adjusts the response tone.

* **Task Assistant with reminders**
  Users can add cybersecurity-related tasks with a title, description and optional reminder date.

* **MySQL database task storage**
  The Task Assistant stores cybersecurity tasks in the MySQL database `cybersecurity_chatbot_db`. The `CyberTasks` table stores the task title, description, reminder date, completion status, created date and completed date.

* **Database actions**
  Users can add, view, complete, reopen and delete tasks. These actions are synchronised between the graphical user interface and the MySQL database.

* **Cybersecurity quiz game**
  The application includes a quiz with more than ten cybersecurity questions.

* **Mixed quiz question types**
  The quiz includes multiple choice and true or false questions.

* **Immediate quiz feedback**
  The user receives feedback after each quiz answer.

* **Quiz score tracking**
  The final quiz score is displayed at the end of the quiz.

* **Natural language processing simulation**
  The chatbot recognises command-style phrases such as `add a task to update my password tomorrow`, `show tasks`, `complete task 1`, `delete task 1`, `start quiz` and `show activity log`.

* **Activity log**
  The activity log records recent chatbot actions such as task actions, reminders, quiz attempts and natural language command actions.

* **Input validation and error handling**
  The application handles empty input, invalid names, unknown questions and database connection issues with helpful messages.

* **Object-oriented structure**
  The project uses separate folders and classes for audio, core logic, data access, database scripts, models, resources and user interface code.

* **Generic collections**
  The application uses dictionaries, lists and arrays to manage topics, responses, tasks, quiz questions and activity logs.

* **Delegate usage**
  A delegate is used in the response engine to format chatbot responses before they are returned to the graphical user interface.

* **GitHub Actions build workflow**
  The repository includes a GitHub Actions workflow that restores and builds the .NET 8 Windows Presentation Foundation project.

* **GitHub releases and tags**
  The repository includes release tags for the final POE development stages.

---

## GitHub Version Control, Workflow and Releases

This repository includes meaningful GitHub commits showing the development progress of the final POE application.

---

### Commit History Evidence

The project includes commits for:

* Creating the renamed Part 3 project baseline
* Keeping the Part 1 and Part 2 chatbot functionality
* Adding clearer comments to the response engine
* Adding the cybersecurity task assistant foundation
* Adding activity log models and logic
* Adding the quiz question model and quiz engine
* Adding the natural language processing command processor
* Integrating the task assistant, quiz game and activity log into the graphical user interface
* Adding MySQL database integration for task storage
* Adding the SQL database setup script
* Adding MySQL database screenshot evidence
* Updating screenshots and README documentation
* Updating GitHub Actions build evidence

---

### GitHub Actions Workflow

The project includes a GitHub Actions workflow file:

```text
.github/workflows/dotnet-desktop.yml
```

The workflow:

* Runs on pushes and pull requests to `main` or `master`
* Checks out the repository code
* Sets up the .NET 8 Software Development Kit
* Restores project dependencies
* Builds the Windows Presentation Foundation project in Release configuration

The successful workflow run is shown in the README screenshot section.

---

### Releases and Tags

The final POE submission includes release tags that show progress at different development points:

```text
v3.0.0-task-assistant
v3.1.0-quiz-and-natural-language-processing
v3.2.0-final-poe
```

Each release explains:

* What the version is about
* What was added or changed
* The purpose of the release
* How to run the application
* Known limitations or future improvements

---

### Release Notes Summary

#### `v3.0.0-task-assistant`

This release introduces the cybersecurity task assistant foundation. It adds task models, task management logic, reminder support and activity logging support.

#### `v3.1.0-quiz-and-natural-language-processing`

This release adds the cybersecurity quiz game and simulated natural language processing command processor. It introduces quiz questions, quiz scoring, feedback and natural language command recognition.

#### `v3.2.0-final-poe`

This release finalises the Part 3 application. It integrates the task assistant, MySQL database storage, quiz game, natural language processing simulation and activity log into the final Windows Presentation Foundation interface.

---

## Known Limitations and Future Improvements

The chatbot uses simulated keyword recognition and command matching rather than a full artificial intelligence natural language processing model. This is suitable for the POE requirement because the application demonstrates natural language processing simulation through structured command recognition and string matching.

The activity log stores recent actions during the current application session. A future improvement would be to export the activity log or save it permanently.

The quiz uses a fixed set of cybersecurity questions. A future improvement would be to randomise the question order or load questions from an external file.

The MySQL connection currently uses local database settings for a development computer. A future improvement would be to store the connection string in a configuration file instead of editing `DatabaseConnection.cs`.

---

## Code Attribution

All sources referenced during development are listed below and included as inline comments in the relevant source files.

---

### 1. Windows Presentation Foundation Documentation

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/desktop/wpf/
* **Used in:** `MainWindow.xaml`, `MainWindow.xaml.cs`, `App.xaml`
* **Date Accessed:** 11 May 2026

---

### 2. XAML Overview for Windows Presentation Foundation

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/desktop/wpf/xaml/
* **Used in:** `App.xaml`, `MainWindow.xaml`
* **Date Accessed:** 11 May 2026

---

### 3. Windows Presentation Foundation Controls

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/
* **Used in:** `MainWindow.xaml`, `MainWindow.xaml.cs`
* **Date Accessed:** 11 May 2026

---

### 4. Routed Events Overview

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/routed-events-overview
* **Used in:** `MainWindow.xaml.cs`
* **Date Accessed:** 11 May 2026

---

### 5. ControlTemplate Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.controltemplate
* **Used in:** `MainWindow.xaml`
* **Date Accessed:** 11 May 2026

---

### 6. Grid Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.grid
* **Used in:** `MainWindow.xaml`
* **Date Accessed:** 11 May 2026

---

### 7. TabControl Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.tabcontrol
* **Used in:** `MainWindow.xaml`
* **Date Accessed:** 11 May 2026

---

### 8. DatePicker Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.datepicker
* **Used in:** `MainWindow.xaml`
* **Date Accessed:** 11 May 2026

---

### 9. SoundPlayer Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer
* **Used in:** `Audio/AudioPlayer.cs`
* **Date Accessed:** 11 May 2026

---

### 10. Path.Combine Method

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine
* **Used in:** `Audio/AudioPlayer.cs`
* **Date Accessed:** 11 May 2026

---

### 11. File.Exists Method

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.io.file.exists
* **Used in:** `Audio/AudioPlayer.cs`
* **Date Accessed:** 11 May 2026

---

### 12. Console Application ASCII Design

* **Author:** Programming is Fun
* **Link:** https://programmingisfun.com/command-line-ascii-design/
* **Used in:** `UI/AsciiArt.cs`
* **Date Accessed:** 11 May 2026

---

### 13. Verbatim Text and Strings

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/verbatim
* **Used in:** `UI/AsciiArt.cs`
* **Date Accessed:** 11 May 2026

---

### 14. C# Classes and Objects

* **Author:** W3Schools
* **Link:** https://www.w3schools.com/cs/cs_classes.php
* **Used in:** `Models/UserProfile.cs`, `Models/CyberTask.cs`, `Models/QuizQuestion.cs`, `Models/ActivityLogEntry.cs`, `Models/NlpCommandResult.cs`, `Models/QuizAnswerResult.cs`
* **Date Accessed:** 11 May 2026

---

### 15. Properties

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties
* **Used in:** `Models/UserProfile.cs`, `Models/CyberTask.cs`, `Models/QuizQuestion.cs`, `Models/ActivityLogEntry.cs`
* **Date Accessed:** 11 May 2026

---

### 16. C# String Methods

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/csharp/how-to/compare-strings
* **Used in:** `Core/InputValidator.cs`, `Core/ResponseEngine.cs`, `Core/NlpCommandProcessor.cs`
* **Date Accessed:** 11 May 2026

---

### 17. Data Sanitization in C#

* **Author:** Anderson Bueno
* **Link:** https://medium.com/@anderson.buenogod/data-sanitization-in-c-security-performance-and-best-practices-73bca8d88e25
* **Used in:** `Core/InputValidator.cs`
* **Date Accessed:** 11 May 2026

---

### 18. Dictionary Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2
* **Used in:** `Core/ResponseEngine.cs`
* **Date Accessed:** 11 May 2026

---

### 19. List Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1
* **Used in:** `Core/TaskManager.cs`, `Core/ActivityLogger.cs`, `Core/QuizEngine.cs`, `Models/QuizQuestion.cs`
* **Date Accessed:** 11 May 2026

---

### 20. Work with Delegate Types in C#

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/
* **Used in:** `Core/ResponseEngine.cs`
* **Date Accessed:** 11 May 2026

---

### 21. Random Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.random
* **Used in:** `Core/ResponseEngine.cs`
* **Date Accessed:** 11 May 2026

---

### 22. StringBuilder Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder
* **Used in:** `MainWindow.xaml.cs`, `Core/TaskManager.cs`, `Core/ActivityLogger.cs`
* **Date Accessed:** 11 May 2026

---

### 23. Task Class

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task
* **Used in:** `MainWindow.xaml.cs`
* **Date Accessed:** 11 May 2026

---

### 24. DateTime Struct

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.datetime
* **Used in:** `Models/CyberTask.cs`, `Models/ActivityLogEntry.cs`, `Core/TaskManager.cs`, `Core/NlpCommandProcessor.cs`
* **Date Accessed:** 11 May 2026

---

### 25. Language Integrated Query

* **Author:** Microsoft Learn
* **Link:** https://learn.microsoft.com/en-us/dotnet/csharp/linq/
* **Used in:** `Core/TaskManager.cs`
* **Date Accessed:** 11 May 2026

---

### 26. MySQL Connector NET Developer Guide

* **Author:** Oracle
* **Link:** https://dev.mysql.com/doc/connector-net/en/
* **Used in:** `Data/DatabaseConnection.cs`, `Data/TaskRepository.cs`
* **Date Accessed:** 21 June 2026

---

### 27. MySQL CREATE DATABASE Statement

* **Author:** MySQL Documentation
* **Link:** https://dev.mysql.com/doc/refman/8.4/en/create-database.html
* **Used in:** `Database/cybersecurity_tasks.sql`
* **Date Accessed:** 21 June 2026

---

### 28. MySQL CREATE TABLE Statement

* **Author:** MySQL Documentation
* **Link:** https://dev.mysql.com/doc/refman/8.4/en/create-table.html
* **Used in:** `Database/cybersecurity_tasks.sql`
* **Date Accessed:** 21 June 2026

---

### 29. MySQL Data Types

* **Author:** MySQL Documentation
* **Link:** https://dev.mysql.com/doc/refman/8.4/en/data-types.html
* **Used in:** `Database/cybersecurity_tasks.sql`
* **Date Accessed:** 21 June 2026

---

<div align="center">

**PROG6221 - Programming 2A | Final POE Part 3**

</div>
