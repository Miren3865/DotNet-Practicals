using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem.DAL
{
    public class DatabaseHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["StudentManagementDB"].ConnectionString;

        // Method to get SqlConnection
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Insert or Update using DataSet
        public static bool ExecuteNonQueryWithDataSet(string query, SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Students WHERE 1=0", conn);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "Students");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
        }

        // Read data using DataReader (fast, forward-only)
        public static DataTable ExecuteReaderQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            return dt;
        }

        // Get data using DataSet (for manipulation)
        public static DataSet GetDataSet(string query, SqlParameter[] parameters = null)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            return ds;
        }

        // Generate Unique StudentID
        public static string GenerateStudentID(string studentName)
        {
            string initials = "";
            string[] nameParts = studentName.Trim().Split(' ');

            foreach (string part in nameParts)
            {
                if (!string.IsNullOrEmpty(part))
                {
                    initials += part[0];
                }
            }

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            return (initials + timestamp).ToUpper();
        }

        // Check if Roll Number exists
        public static bool IsRollNumberExists(string rollNumber, string excludeStudentID = "")
        {
            string query = "SELECT COUNT(*) FROM Students WHERE RollNumber = @RollNumber";
            if (!string.IsNullOrEmpty(excludeStudentID))
            {
                query += " AND StudentID != @StudentID";
            }

            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RollNumber", rollNumber);
                    if (!string.IsNullOrEmpty(excludeStudentID))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", excludeStudentID);
                    }
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}