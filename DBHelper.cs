using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace PetManagementSystem
{
    class DatabaseHelper
    {
        private static string connectionString =
            "Server=localhost;" +
            "Database=petmanagement;" +
            "Uid=root;" +
            "Pwd=Amina4481;" +
            "Port=3306;" +
            "SslMode=Preferred;";
          

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    con.Open();
                    MySqlDataAdapter da =
                        new MySqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool ExecuteQuery(string query)
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    con.Open();
                    MySqlCommand cmd =
                        new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}