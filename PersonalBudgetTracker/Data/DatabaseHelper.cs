using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace PersonalBudgetTracker.Data
{
    public static class DatabaseHelper
    {
        private static string _resolvedServer = null;

        private static readonly string[] CandidateServers = new[]
        {
            @"(localdb)\MSSQLLocalDB",
            @".\SQLEXPRESS",
            @"localhost",
            @"(localdb)\ProjectsV13"
        };

        public static string ConnectionString
        {
            get
            {
                if (_resolvedServer == null)
                {
                    InitializeDatabase();
                }
                return $@"Server={_resolvedServer};Database=BudgetTrackerDB;Trusted_Connection=True;";
            }
        }

        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);

        public static void InitializeDatabase()
        {
            foreach (string server in CandidateServers)
            {
                try
                {
                    string masterConnStr = $@"Server={server};Database=master;Trusted_Connection=True;Connection Timeout=3;";
                    using (var conn = new SqlConnection(masterConnStr))
                    {
                        conn.Open();
                        _resolvedServer = server;

                        // 1. Create database if it does not exist on this machine
                        string createDbSql = @"
                            IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BudgetTrackerDB')
                            BEGIN
                                CREATE DATABASE [BudgetTrackerDB];
                            END";
                        using (var cmd = new SqlCommand(createDbSql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // 2. Create tables & seed default admin user if missing
                    string dbConnStr = $@"Server={_resolvedServer};Database=BudgetTrackerDB;Trusted_Connection=True;";
                    using (var dbConn = new SqlConnection(dbConnStr))
                    {
                        dbConn.Open();
                        string setupTablesSql = @"
                            IF OBJECT_ID(N'Users', N'U') IS NULL
                            BEGIN
                                CREATE TABLE Users (
                                    UserID INT IDENTITY(1,1) PRIMARY KEY,
                                    Username NVARCHAR(50) NOT NULL UNIQUE,
                                    PasswordHash NVARCHAR(64) NOT NULL
                                );
                                INSERT INTO Users (Username, PasswordHash)
                                VALUES ('admin', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f');
                            END

                            IF OBJECT_ID(N'Transactions', N'U') IS NULL
                            BEGIN
                                CREATE TABLE Transactions (
                                    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
                                    Amount DECIMAL(18, 2) NOT NULL CHECK (Amount > 0),
                                    [Date] DATE NOT NULL,
                                    [Type] NVARCHAR(20) NOT NULL,
                                    Category NVARCHAR(50) NOT NULL,
                                    [Description] NVARCHAR(255) NULL
                                );
                            END

                            IF OBJECT_ID(N'Budgets', N'U') IS NULL
                            BEGIN
                                CREATE TABLE Budgets (
                                    BudgetID INT IDENTITY(1,1) PRIMARY KEY,
                                    Amount DECIMAL(18, 2) NOT NULL CHECK (Amount > 0),
                                    [Month] INT NOT NULL CHECK ([Month] BETWEEN 1 AND 12),
                                    [Year] INT NOT NULL,
                                    CONSTRAINT UQ_MonthYear UNIQUE ([Month], [Year])
                                );
                            END";

                        using (var cmd = new SqlCommand(setupTablesSql, dbConn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    return; // Successfully connected and initialized
                }
                catch
                {
                    // Try the next server name in CandidateServers
                }
            }

            throw new Exception("Could not connect to any local SQL Server instance ((localdb)\\MSSQLLocalDB, .\\SQLEXPRESS, or localhost).");
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
