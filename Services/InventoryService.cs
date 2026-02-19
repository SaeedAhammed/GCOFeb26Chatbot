using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace GCOFeb26Chatbot.Services
{
    public class InventoryService
    {
        private readonly string _connectionString;

        public InventoryService(string dbPath = "./inventory.db")
        {
            _connectionString = $"Data Source={dbPath}";
        }

        public void InitializeDatabase()
        {
            // Create database from SQL script if it doesn't exist
            if (!File.Exists("./inventory.db"))
            {
                CreateDatabaseFromScript();
            }
        }

        private void CreateDatabaseFromScript()
        {
            try
            {
                string sqlScript = File.ReadAllText("./inventory_setup.sql");
                
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = sqlScript;
                command.ExecuteNonQuery();

                Console.WriteLine("Database initialized successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
            }
        }

        public string CheckAvailability(string productName, string size)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT stock_count 
                    FROM inventory 
                    WHERE LOWER(product_name) = LOWER($productName) 
                    AND LOWER(size) = LOWER($size)";
                
                command.Parameters.AddWithValue("$productName", productName);
                command.Parameters.AddWithValue("$size", size ?? "");

                var result = command.ExecuteScalar();
                
                if (result == null)
                    return "Product not found.";

                int stock = Convert.ToInt32(result);
                
                if (stock > 0)
                    return $"Yes ({stock} in stock)";
                else
                    return "0 / Out of stock";
            }
            catch (Exception ex)
            {
                return $"Error querying database: {ex.Message}";
            }
        }

        public string GetStockCount(string productName, string size)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT stock_count 
                    FROM inventory 
                    WHERE LOWER(product_name) = LOWER($productName) 
                    AND LOWER(size) = LOWER($size)";
                
                command.Parameters.AddWithValue("$productName", productName);
                command.Parameters.AddWithValue("$size", size ?? "");

                var result = command.ExecuteScalar();
                
                if (result == null)
                    return "Product not found.";

                return result.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public string GetPrice(string productName)
        {
            try
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT price 
                    FROM inventory 
                    WHERE LOWER(product_name) = LOWER($productName)
                    LIMIT 1";
                
                command.Parameters.AddWithValue("$productName", productName);

                var result = command.ExecuteScalar();
                
                if (result == null)
                    return "Product not found.";

                decimal price = Convert.ToDecimal(result);
                return $"£{price:F2}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}
