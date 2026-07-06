/*
    CODE ATTRIBUTION

    TITLE: MySQL Connector/NET Developer Guide
    AUTHOR: Oracle
    DATE: Accessed 21 June 2026
    AVAILABLE: <https://dev.mysql.com/doc/connector-net/en/>

    TITLE: MySqlCommand Class
    AUTHOR: Oracle
    DATE: Accessed 21 June 2026
    AVAILABLE: <https://dev.mysql.com/doc/dev/connector-net/latest/api/data_api/MySql.Data.MySqlClient.MySqlCommand.html>

    TITLE: MySqlDataReader Class
    AUTHOR: Oracle
    DATE: Accessed 21 June 2026
    AVAILABLE: <https://dev.mysql.com/doc/dev/connector-net/latest/api/data_api/MySql.Data.MySqlClient.MySqlDataReader.html>
*/

using MySql.Data.MySqlClient;
using PROG6221_POE_P3_ST10481447.Models;
using System;
using System.Collections.Generic;

namespace PROG6221_POE_P3_ST10481447.Data
{
    public class TaskRepository
    {
        public void EnsureDatabaseSetup()
        {
            // This method creates the database and task table if they do not already exist.
            using (MySqlConnection serverConnection = DatabaseConnection.CreateServerConnection())
            {
                serverConnection.Open();

                string createDatabaseQuery =
                    "CREATE DATABASE IF NOT EXISTS " + DatabaseConnection.DatabaseName + ";";

                using (MySqlCommand createDatabaseCommand = new MySqlCommand(createDatabaseQuery, serverConnection))
                {
                    createDatabaseCommand.ExecuteNonQuery();
                }
            }

            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string createTableQuery =
                    "CREATE TABLE IF NOT EXISTS CyberTasks (" +
                    "TaskId INT AUTO_INCREMENT PRIMARY KEY, " +
                    "Title VARCHAR(200) NOT NULL, " +
                    "Description TEXT NOT NULL, " +
                    "ReminderDate DATETIME NULL, " +
                    "IsCompleted BOOLEAN NOT NULL DEFAULT FALSE, " +
                    "CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, " +
                    "CompletedDate DATETIME NULL" +
                    ");";

                using (MySqlCommand createTableCommand = new MySqlCommand(createTableQuery, databaseConnection))
                {
                    createTableCommand.ExecuteNonQuery();
                }
            }
        }

        public CyberTask AddTask(string title, string description, DateTime? reminderDate)
        {
            // This method inserts a new cybersecurity task into the MySQL database.
            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string insertQuery =
                    "INSERT INTO CyberTasks (Title, Description, ReminderDate, IsCompleted, CreatedDate, CompletedDate) " +
                    "VALUES (@Title, @Description, @ReminderDate, @IsCompleted, @CreatedDate, @CompletedDate);";

                using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, databaseConnection))
                {
                    insertCommand.Parameters.AddWithValue("@Title", title);
                    insertCommand.Parameters.AddWithValue("@Description", description);

                    if (reminderDate.HasValue)
                    {
                        insertCommand.Parameters.AddWithValue("@ReminderDate", reminderDate.Value);
                    }
                    else
                    {
                        insertCommand.Parameters.AddWithValue("@ReminderDate", DBNull.Value);
                    }

                    insertCommand.Parameters.AddWithValue("@IsCompleted", false);
                    insertCommand.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    insertCommand.Parameters.AddWithValue("@CompletedDate", DBNull.Value);

                    insertCommand.ExecuteNonQuery();

                    int newTaskId = Convert.ToInt32(insertCommand.LastInsertedId);

                    CyberTask createdTask = FindTaskById(newTaskId);

                    return createdTask;
                }
            }
        }

        public List<CyberTask> GetAllTasks()
        {
            // This method reads all cybersecurity tasks from the MySQL database.
            List<CyberTask> cyberTasks = new List<CyberTask>();

            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string selectQuery =
                    "SELECT TaskId, Title, Description, ReminderDate, IsCompleted, CreatedDate, CompletedDate " +
                    "FROM CyberTasks " +
                    "ORDER BY TaskId ASC;";

                using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, databaseConnection))
                {
                    using (MySqlDataReader dataReader = selectCommand.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            CyberTask cyberTask = BuildTaskFromReader(dataReader);
                            cyberTasks.Add(cyberTask);
                        }
                    }
                }
            }

            return cyberTasks;
        }

        public CyberTask FindTaskById(int taskId)
        {
            // This method reads one task from the database using its task ID.
            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string selectQuery =
                    "SELECT TaskId, Title, Description, ReminderDate, IsCompleted, CreatedDate, CompletedDate " +
                    "FROM CyberTasks " +
                    "WHERE TaskId = @TaskId;";

                using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, databaseConnection))
                {
                    selectCommand.Parameters.AddWithValue("@TaskId", taskId);

                    using (MySqlDataReader dataReader = selectCommand.ExecuteReader())
                    {
                        if (dataReader.Read())
                        {
                            CyberTask cyberTask = BuildTaskFromReader(dataReader);
                            return cyberTask;
                        }
                    }
                }
            }

            throw new InvalidOperationException("The selected task could not be found in the MySQL database.");
        }

        public bool TryCompleteTask(int taskId, out CyberTask? completedTask)
        {
            // This method updates the selected task as completed in the MySQL database.
            completedTask = null;

            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string updateQuery =
                    "UPDATE CyberTasks " +
                    "SET IsCompleted = @IsCompleted, CompletedDate = @CompletedDate " +
                    "WHERE TaskId = @TaskId;";

                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, databaseConnection))
                {
                    updateCommand.Parameters.AddWithValue("@IsCompleted", true);
                    updateCommand.Parameters.AddWithValue("@CompletedDate", DateTime.Now);
                    updateCommand.Parameters.AddWithValue("@TaskId", taskId);

                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        return false;
                    }
                }
            }

            completedTask = FindTaskById(taskId);
            return true;
        }

        public bool TryReopenTask(int taskId, out CyberTask? reopenedTask)
        {
            // This method moves a completed task back to pending in the MySQL database.
            reopenedTask = null;

            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string updateQuery =
                    "UPDATE CyberTasks " +
                    "SET IsCompleted = @IsCompleted, CompletedDate = @CompletedDate " +
                    "WHERE TaskId = @TaskId;";

                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, databaseConnection))
                {
                    updateCommand.Parameters.AddWithValue("@IsCompleted", false);
                    updateCommand.Parameters.AddWithValue("@CompletedDate", DBNull.Value);
                    updateCommand.Parameters.AddWithValue("@TaskId", taskId);

                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        return false;
                    }
                }
            }

            reopenedTask = FindTaskById(taskId);
            return true;
        }

        public bool TryDeleteTask(int taskId, out CyberTask? deletedTask)
        {
            // This method deletes the selected task from the MySQL database.
            deletedTask = null;

            try
            {
                deletedTask = FindTaskById(taskId);
            }
            catch
            {
                return false;
            }

            using (MySqlConnection databaseConnection = DatabaseConnection.CreateDatabaseConnection())
            {
                databaseConnection.Open();

                string deleteQuery =
                    "DELETE FROM CyberTasks " +
                    "WHERE TaskId = @TaskId;";

                using (MySqlCommand deleteCommand = new MySqlCommand(deleteQuery, databaseConnection))
                {
                    deleteCommand.Parameters.AddWithValue("@TaskId", taskId);

                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        deletedTask = null;
                        return false;
                    }
                }
            }

            return true;
        }

        private CyberTask BuildTaskFromReader(MySqlDataReader dataReader)
        {
            // This method converts one database row into a CyberTask object.
            int taskId = Convert.ToInt32(dataReader["TaskId"]);
            string title = Convert.ToString(dataReader["Title"]) ?? string.Empty;
            string description = Convert.ToString(dataReader["Description"]) ?? string.Empty;

            DateTime? reminderDate = null;

            if (dataReader["ReminderDate"] != DBNull.Value)
            {
                reminderDate = Convert.ToDateTime(dataReader["ReminderDate"]);
            }

            bool isCompleted = Convert.ToBoolean(dataReader["IsCompleted"]);
            DateTime createdDate = Convert.ToDateTime(dataReader["CreatedDate"]);

            DateTime? completedDate = null;

            if (dataReader["CompletedDate"] != DBNull.Value)
            {
                completedDate = Convert.ToDateTime(dataReader["CompletedDate"]);
            }

            CyberTask cyberTask = new CyberTask(
                taskId,
                title,
                description,
                reminderDate,
                isCompleted,
                createdDate,
                completedDate);

            return cyberTask;
        }
    }
}