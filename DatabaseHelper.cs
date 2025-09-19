using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;

namespace Blood_Bank_ManagementSystem
{
    public static class DatabaseHelper
    {
        private static readonly string DbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BloodBank.mdf");
        private static readonly string ConnectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={DbFile};Integrated Security=True;Connect Timeout=30";

        public static void EnsureDatabase()
        {
            if (!File.Exists(DbFile))
            {
                CreateDatabase();
            }
            EnsureTables();
        }

        private static void CreateDatabase()
        {
            // Create the database file by connecting to LocalDB with AttachDbFilename
            using (var connection = new SqlConnection($"Data Source=(LocalDB)\\MSSQLLocalDB;Integrated Security=True;"))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"CREATE DATABASE [BloodBank] ON (NAME='BloodBank', FILENAME='{DbFile}')";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureTables()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Donor' AND xtype='U')
CREATE TABLE Donor (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(100) NOT NULL,
    FatherName NVARCHAR(100),
    MotherName NVARCHAR(100),
    DateOfBirth DATE,
    Email NVARCHAR(100),
    Mobile NVARCHAR(20),
    Gender NVARCHAR(20),
    City NVARCHAR(100),
    BloodGroup NVARCHAR(10),
    Address NVARCHAR(200)
);
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Stock' AND xtype='U')
CREATE TABLE Stock (
    BloodGroup NVARCHAR(10) PRIMARY KEY,
    Units INT NOT NULL
);
";
                    cmd.ExecuteNonQuery();
                }
                // Ensure all blood groups exist in Stock
                string[] groups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
                foreach (var g in groups)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM Stock WHERE BloodGroup=@g) INSERT INTO Stock (BloodGroup, Units) VALUES (@g, 0)";
                        cmd.Parameters.AddWithValue("@g", g);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
