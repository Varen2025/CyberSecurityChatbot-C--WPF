/*
    CODE ATTRIBUTION

    TITLE: MySQL Connector/NET Developer Guide
    AUTHOR: Oracle
    DATE: Accessed 21 June 2026
    AVAILABLE: <https://dev.mysql.com/doc/connector-net/en/>

    TITLE: MySqlConnection Class
    AUTHOR: Oracle
    DATE: Accessed 21 June 2026
    AVAILABLE: <https://dev.mysql.com/doc/dev/connector-net/latest/api/data_api/MySql.Data.MySqlClient.MySqlConnection.html>
*/

using MySql.Data.MySqlClient;

namespace PROG6221_POE_P3_ST10481447.Data
{
    public static class DatabaseConnection
    {
        // This constant stores the MySQL server address used by the local MySQL Workbench installation.
        private const string ServerName = "localhost";

        // This constant stores the MySQL server port.
        private const uint ServerPort = 3306;

        // This constant stores the MySQL username.
        private const string UserName = "root";

        // This constant stores the MySQL password.
        // Change this value if your MySQL root user has a password.
        private const string Password = "Varen2026!";

        // This constant stores the database name used for the Part 3 task assistant.
        public const string DatabaseName = "cybersecurity_chatbot_db";

        public static MySqlConnection CreateServerConnection()
        {
            // This method creates a connection to the MySQL server before the database is selected.
            MySqlConnectionStringBuilder connectionStringBuilder = new MySqlConnectionStringBuilder();

            connectionStringBuilder.Server = ServerName;
            connectionStringBuilder.Port = ServerPort;
            connectionStringBuilder.UserID = UserName;
            connectionStringBuilder.Password = Password;
            connectionStringBuilder.SslMode = MySqlSslMode.None;
            connectionStringBuilder.AllowPublicKeyRetrieval = true;

            MySqlConnection mysqlConnection = new MySqlConnection(connectionStringBuilder.ConnectionString);

            return mysqlConnection;
        }

        public static MySqlConnection CreateDatabaseConnection()
        {
            // This method creates a connection directly to the chatbot task database.
            MySqlConnectionStringBuilder connectionStringBuilder = new MySqlConnectionStringBuilder();

            connectionStringBuilder.Server = ServerName;
            connectionStringBuilder.Port = ServerPort;
            connectionStringBuilder.UserID = UserName;
            connectionStringBuilder.Password = Password;
            connectionStringBuilder.Database = DatabaseName;
            connectionStringBuilder.SslMode = MySqlSslMode.None;
            connectionStringBuilder.AllowPublicKeyRetrieval = true;

            MySqlConnection mysqlConnection = new MySqlConnection(connectionStringBuilder.ConnectionString);

            return mysqlConnection;
        }
    }
}