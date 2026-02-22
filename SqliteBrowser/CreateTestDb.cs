using System;
using Microsoft.Data.Sqlite;
using System.IO;

namespace SqliteBrowser;

class CreateTestDb
{
    public static void Create()
    {
        string dbName = "test.db";
        // Ensure clean state
        if (File.Exists(dbName)) File.Delete(dbName);
        
        string connectionString = $"Data Source={dbName}";
        
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            
            // Create Users table
            // Note: INTEGER PRIMARY KEY is auto-increment in SQLite
            string sql = "CREATE TABLE Users (Id INTEGER PRIMARY KEY, Name TEXT, Email TEXT)";
            using (var cmd = new SqliteCommand(sql, conn)) cmd.ExecuteNonQuery();
            
            // Insert data
            using (var cmd = new SqliteCommand("INSERT INTO Users (Name, Email) VALUES ('Alice', 'alice@example.com')", conn)) cmd.ExecuteNonQuery();
            using (var cmd = new SqliteCommand("INSERT INTO Users (Name, Email) VALUES ('Bob', 'bob@example.com')", conn)) cmd.ExecuteNonQuery();
            
            // Create Products table
            sql = "CREATE TABLE Products (Id INTEGER PRIMARY KEY, ProductName TEXT, Price REAL)";
            using (var cmd = new SqliteCommand(sql, conn)) cmd.ExecuteNonQuery();
            
             using (var cmd = new SqliteCommand("INSERT INTO Products (ProductName, Price) VALUES ('Laptop', 999.99)", conn)) cmd.ExecuteNonQuery();
             using (var cmd = new SqliteCommand("INSERT INTO Products (ProductName, Price) VALUES ('Mouse', 19.99)", conn)) cmd.ExecuteNonQuery();
        }
        
        Console.WriteLine($"Created {dbName} successfully.");
    }
}
