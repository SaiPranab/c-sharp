using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class _06_Sql
    {
        public static void Main6(string[] args)
        {
            using MySqlConnection conn = TestConnection();

            try
            {
                // ========================== INSERT QUERY ============================
                //String sql = "INSERT INTO Users VALUES (@id, @name, @email)";
                //using MySqlCommand mySqlCommand = new MySqlCommand(sql, conn);
                //mySqlCommand.Parameters.AddWithValue("id", 10);
                //mySqlCommand.Parameters.AddWithValue("name", "Sai");
                //mySqlCommand.Parameters.AddWithValue("email", "Sai@gmail.com");

                //mySqlCommand.ExecuteNonQuery();
                //Console.WriteLine("Inserted successfully");


                // =========================== UPDATE QUERY ============================
                //string sql = "UPDATE Users SET Name = @name WHERE Id = @id";
                //using var cmd = new MySqlCommand(sql, conn);

                //    cmd.Parameters.AddWithValue("@name", "Pranab");
                //    cmd.Parameters.AddWithValue("@id", 10);
                //    int rowsAffected = cmd.ExecuteNonQuery();

                //    Console.WriteLine($"[UPDATE] {rowsAffected} row(s) updated.");


                // ========================= READ QUERY ==============================
                //String sql = "SELECT Id, Name, Email FROM Users";
                //using var cmd = new MySqlCommand(sql, conn);

                //// ExecuteReader is the C# equivalent of executeQuery()
                //using MySqlDataReader reader = cmd.ExecuteReader();
                //while (reader.Read())
                //{
                //    // Accessing columns by name (similar to rs.getString("Name"))
                //    Console.WriteLine($"- ID: {reader["Id"]}, Name: {reader["Name"]}, Email: {reader["Email"]}");
                //}


                // ======================== DELETE QUERY ===========================
                //string sql = "DELETE FROM Users WHERE Id = @id";
                //using var cmd = new MySqlCommand(sql, conn);
                //    cmd.Parameters.AddWithValue("@id", 10);
                //    cmd.ExecuteNonQuery();
                //    Console.WriteLine("[DELETE] User removed.");
            }
            catch (MySqlException e)
            {
                Console.WriteLine("Caught: " + e.Message);
            }
        }

        static MySqlConnection TestConnection()
        {
            String connString = "server=localhost;database=test;user=root;password=tiger";

            MySqlConnection conn = new MySqlConnection(connString);
            try
            {
                Console.WriteLine("Connecting to MySQL...");
                conn.Open();
                Console.WriteLine("Success! Connected");
                return conn;
            }
            catch (MySqlException e)
            {
                Console.WriteLine("Connection failed" + e);
                return null;

            }
        }
    }
}
