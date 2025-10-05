using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace FacultyProfileSystem
{
    public partial class ViewFaculty : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["Username"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                BindFacultyGrid();
            }
        }

        private void BindFacultyGrid(string searchTerm = "")
        {
            string connectionString = ConfigurationManager.ConnectionStrings["FacultyDBConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT FacultyID, EmployeeID, FullName, Department, HighestQualification, 
                               Specialization, Experience, EmailID, MobileNumber, CreatedDate 
                               FROM Faculty";

                // Add search filter if search term provided
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += @" WHERE FullName LIKE @SearchTerm 
                               OR Department LIKE @SearchTerm 
                               OR EmployeeID LIKE @SearchTerm 
                               OR Specialization LIKE @SearchTerm";
                }

                query += " ORDER BY CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                }

                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvFaculty.DataSource = dt;
                    gvFaculty.DataBind();

                    // Update record count
                    lblRecordCount.Text = $"Total Records: {dt.Rows.Count}";

                    // Show info message if search was performed
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        pnlInfo.Visible = true;
                        lblInfo.Text = $"Search results for '{searchTerm}' - Found {dt.Rows.Count} record(s)";
                    }
                    else
                    {
                        pnlInfo.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    pnlInfo.Visible = true;
                    lblInfo.Text = "Error loading faculty data: " + ex.Message;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            BindFacultyGrid(searchTerm);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            BindFacultyGrid();
        }

        protected void gvFaculty_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int facultyID = Convert.ToInt32(gvFaculty.DataKeys[e.RowIndex].Value);

                if (DeleteFaculty(facultyID))
                {
                    pnlInfo.Visible = true;
                    lblInfo.Text = "Faculty record deleted successfully!";
                    BindFacultyGrid();
                }
                else
                {
                    pnlInfo.Visible = true;
                    lblInfo.Text = "Failed to delete faculty record.";
                }
            }
            catch (Exception ex)
            {
                pnlInfo.Visible = true;
                lblInfo.Text = "Error: " + ex.Message;
            }
        }

        private bool DeleteFaculty(int facultyID)
        {
            bool success = false;
            string connectionString = ConfigurationManager.ConnectionStrings["FacultyDBConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Faculty WHERE FacultyID = @FacultyID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FacultyID", facultyID);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    success = rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Database error: " + ex.Message);
                }
            }

            return success;
        }
    }
}