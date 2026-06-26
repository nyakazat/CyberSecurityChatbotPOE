
using MySqlConnector;
using System;
using System.Collections.Generic;

namespace CyberSecurityChatbot2.Services
{
    public class DatabaseService
    {
        private string connectionString = "server=localhost;user=root;password=YOUR_PASSWORD;database=cyberbot;";

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // ADD TASK
        public void AddTask(string title, string description, DateTime? reminder)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO tasks (title, description, reminder_date)
                                 VALUES (@title, @description, @reminder)";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@reminder", reminder);

                cmd.ExecuteNonQuery();
            }
        }

        // GET TASKS
        public List<string> GetTasks()
        {
            List<string> tasks = new List<string>();

            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM tasks";
                var cmd = new MySqlCommand(query, conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string task = $"{reader["id"]}. {reader["title"]} - {reader["description"]}";

                    if (reader["reminder_date"] != DBNull.Value)
                        task += $" | Reminder: {Convert.ToDateTime(reader["reminder_date"]):yyyy-MM-dd HH:mm}";

                    task += (Convert.ToBoolean(reader["is_completed"])) ? " (Completed)" : "";

                    tasks.Add(task);
                }
            }

            return tasks;
        }

        // DELETE TASK
        public void DeleteTask(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM tasks WHERE id = @id";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        // MARK COMPLETE
        public void MarkCompleted(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "UPDATE tasks SET is_completed = TRUE WHERE id = @id";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}