using System;
using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient;

namespace softd123
{
    public partial class MainWindow : Window
    {
        // Connection string for XAMPP
        string connString = "server=localhost;database=labsit_db;uid=root;pwd=;";

        public MainWindow()
        {
            InitializeComponent();
            RefreshView();
        }

        // --- DATABASE REFRESH & EMPTY STATE LOGIC ---
        private void RefreshView()
        {
            DataDisplay.Items.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT name FROM students";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            // This fulfills the "Empty State" requirement
                            DataDisplay.Items.Add("No records yet");
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                DataDisplay.Items.Add(reader["name"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                DataDisplay.Items.Add("Database connection error. Check XAMPP!");
            }
        }

        // --- ADD NAME BUTTON ---
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string newName = InputBox.Text;

            if (!string.IsNullOrWhiteSpace(newName) && newName != "Search here...")
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();
                        string query = "INSERT INTO students (name) VALUES (@name)";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@name", newName);
                        cmd.ExecuteNonQuery();
                    }
                    InputBox.Clear();
                    RefreshView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving: " + ex.Message);
                }
            }
        }

        // --- SEARCH LOGIC (Updates as you type) ---
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchBox.Text == "Search here..." || DataDisplay == null) return;

            DataDisplay.Items.Clear();
            string searchText = SearchBox.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT name FROM students WHERE name LIKE @search";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            DataDisplay.Items.Add("No results found");
                        }
                        else
                        {
                            while (reader.Read())
                            {
                                DataDisplay.Items.Add(reader["name"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception) { /* Silent fail for smooth UI */ }
        }

        // --- REMOVE SELECTED NAME ---
        private void Button_Remove_Click(object sender, RoutedEventArgs e)
        {
            if (DataDisplay.SelectedItem != null && DataDisplay.SelectedItem.ToString() != "No records yet")
            {
                string selectedName = DataDisplay.SelectedItem.ToString();

                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();
                        string query = "DELETE FROM students WHERE name = @name LIMIT 1";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@name", selectedName);
                        cmd.ExecuteNonQuery();
                    }
                    RefreshView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting: " + ex.Message);
                }
            }
        }

        // --- CLEAR ALL RECORDS ---
        private void Button_Clear_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete ALL records?", "Confirm", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();
                        string query = "TRUNCATE TABLE students";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.ExecuteNonQuery();
                    }
                    RefreshView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error clearing: " + ex.Message);
                }
            }
        }

        // --- SEARCH BOX UI HELPERS ---
        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search here...") SearchBox.Text = "";
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text)) SearchBox.Text = "Search here...";
        }
    }
}