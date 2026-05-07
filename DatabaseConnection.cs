using MySql.Data.MySqlClient;
using PeriodTrackerWPF.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace PeriodTrackerWPF.Data
{
    public class DatabaseConnection
    {
        private string _connectionString =
    "server=127.0.0.1;port=3306;database=period_tracking;uid=root;pwd=;";

        public bool TestConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection error: {ex.Message}");
                return false;
            }
        }

        public User GetUserByEmail(string email)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT user_id, username, email, password, last_period_start, cycle_length, period_length, is_email_confirmed, created_at FROM users WHERE email = @email";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@email", email);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserId = reader["user_id"].ToString(),
                                    Username = reader["username"].ToString(),
                                    Email = reader["email"].ToString(),
                                    PasswordHash = reader["password"].ToString(),
                                    LastPeriodStart = reader["last_period_start"] != DBNull.Value ? (DateTime?)reader["last_period_start"] : null,
                                    CycleLength = Convert.ToInt32(reader["cycle_length"]),
                                    PeriodLength = Convert.ToInt32(reader["period_length"]),
                                    IsEmailConfirmed = Convert.ToBoolean(reader["is_email_confirmed"]),
                                    CreatedAt = (DateTime)reader["created_at"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting user: {ex.Message}");
            }
            return null;
        }

        public bool CreateUser(User user)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM users WHERE email = @email";
                    using (var checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@email", user.Email);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (count > 0)
                            return false;
                    }

                    string insertQuery = @"INSERT INTO users 
                        (user_id, username, email, password, cycle_length, period_length, is_email_confirmed, created_at) 
                        VALUES (@userId, @username, @email, @password, @cycleLength, @periodLength, @isEmailConfirmed, @createdAt)";

                    using (var cmd = new MySqlCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", user.UserId);
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@password", user.PasswordHash);
                        cmd.Parameters.AddWithValue("@cycleLength", user.CycleLength);
                        cmd.Parameters.AddWithValue("@periodLength", user.PeriodLength);
                        cmd.Parameters.AddWithValue("@isEmailConfirmed", user.IsEmailConfirmed);
                        cmd.Parameters.AddWithValue("@createdAt", user.CreatedAt);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CreateUser error: {ex.Message}");
                return false;
            }
        }

        // ✅ FIXED METHOD
        public bool UpdateUserSettings(User user)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE users 
                                     SET last_period_start = @lastPeriodStart, 
                                         cycle_length = @cycleLength, 
                                         period_length = @periodLength 
                                     WHERE username = @Username";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@lastPeriodStart",
                            user.LastPeriodStart.HasValue ? (object)user.LastPeriodStart.Value : DBNull.Value);

                        command.Parameters.AddWithValue("@cycleLength", user.CycleLength);
                        command.Parameters.AddWithValue("@periodLength", user.PeriodLength);

                        // 🔥 THIS IS THE FIX
                        command.Parameters.AddWithValue("@Username", user.Username);

                        int result = command.ExecuteNonQuery();

                        System.Diagnostics.Debug.WriteLine($"[UpdateUserSettings] Rows affected: {result}");

                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating user settings: {ex.Message}");
            }
            return false;
        }

        public string GetRandomFunFact()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT content FROM fun_facts ORDER BY RAND() LIMIT 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        return command.ExecuteScalar()?.ToString();
                    }
                }
            }
            catch
            {
                return "Menstrual cycles can be affected by stress, travel, diet changes, and exercise intensity.";
            }
        }

        public List<(string name, string recipe)> GetFoodRecommendations(int phaseId)
        {
            var foods = new List<(string, string)>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT food_name, recipe FROM food_recs WHERE phase_id = @phaseId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@phaseId", phaseId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                foods.Add((reader["food_name"].ToString(), reader["recipe"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Food error: {ex.Message}");
            }

            return foods;
        }

        public List<string> GetActivityRecommendations(int phaseId)
        {
            var activities = new List<string>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT activity_name FROM activity_recs WHERE phase_id = @phaseId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@phaseId", phaseId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                activities.Add(reader["activity_name"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Activity error: {ex.Message}");
            }

            return activities;
        }

        public bool AddFriendByEmail(string userId, string friendEmail)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // 1. Find friend by email
                    string getUserQuery = "SELECT user_id FROM users WHERE email = @email";

                    string friendId = null;

                    using (var cmd = new MySqlCommand(getUserQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@email", friendEmail);

                        var result = cmd.ExecuteScalar();
                        if (result == null)
                            return false;

                        friendId = result.ToString();
                    }

                    // 2. Insert friendship
                    string insertQuery = @"INSERT INTO friendship (user_id, friend_id, status)
                                   VALUES (@userId, @friendId, 'accepted')";

                    using (var cmd = new MySqlCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@friendId", friendId);

                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddFriend error: {ex.Message}");
                return false;
            }
        }

        public List<string> GetFriends(string userId)
        {
            List<string> friends = new List<string>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT u.username
                FROM friendship f
                JOIN users u ON f.friend_id = u.user_id
                WHERE f.user_id = @userId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                friends.Add(reader["username"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetFriends error: {ex.Message}");
            }

            return friends;
        }

        public bool ChangePassword(string userId, string currentPassword, string newPassword)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string checkQuery =
                        "SELECT COUNT(*) FROM users WHERE user_id=@id AND password=@password";

                    using (var checkCmd = new MySqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@id", userId);
                        checkCmd.Parameters.AddWithValue("@password", currentPassword);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count == 0)
                            return false;
                    }

                    string updateQuery =
                        "UPDATE users SET password=@newPassword WHERE user_id=@id";

                    using (var updateCmd = new MySqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                        updateCmd.Parameters.AddWithValue("@id", userId);

                        return updateCmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Password error: {ex.Message}");
                return false;
            }
        }

        public bool UpdatePrivacySettings(
            string userId,
            bool shareCycle,
            bool emailReminders,
            bool irregularCycle)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
UPDATE user_settings
SET
share_cycle = @shareCycle,
email_reminders = @emailReminders,
irregular_cycle = @irregularCycle
WHERE user_id = @userId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@shareCycle", shareCycle);
                        cmd.Parameters.AddWithValue("@emailReminders", emailReminders);
                        cmd.Parameters.AddWithValue("@irregularCycle", irregularCycle);
                        cmd.Parameters.AddWithValue("@userId", userId);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Privacy error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteAccount(string userId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query =
                        "DELETE FROM users WHERE user_id=@userId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete error: {ex.Message}");
                return false;
            }
        }


        public bool SaveDailyLog(string userId, string mood, string symptoms, string notes)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                INSERT INTO daily_logs
                (user_id, mood, symptoms, notes)
                VALUES
                (@userId, @mood, @symptoms, @notes)";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@mood", mood);
                        cmd.Parameters.AddWithValue("@symptoms", symptoms);
                        cmd.Parameters.AddWithValue("@notes", notes);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}