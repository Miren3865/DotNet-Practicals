using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using StudentManagementSystem.DAL;

namespace StudentManagementSystem
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView();
            }
        }

        private void BindGridView()
        {
            try
            {
                string query = "SELECT StudentID, StudentName, RollNumber, Course, EnrollmentDate, EmailID, MobileNumber FROM Students";
                string whereClause = BuildWhereClause();

                if (!string.IsNullOrEmpty(whereClause))
                {
                    query += " WHERE " + whereClause;
                }

                query += " ORDER BY EnrollmentDate DESC";

                // Use DataReader for fast read-only display
                DataTable dt = DatabaseHelper.ExecuteReaderQuery(query);
                gvStudents.DataSource = dt;
                gvStudents.DataBind();

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("No records found matching the filter criteria.", "error");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading data: " + ex.Message, "error");
            }
        }

        private string BuildWhereClause()
        {
            string whereClause = "";

            // Filter by Course
            if (!string.IsNullOrEmpty(ddlFilterCourse.SelectedValue))
            {
                whereClause += $"Course = '{ddlFilterCourse.SelectedValue}'";
            }

            // Filter by Enrollment Year
            if (!string.IsNullOrEmpty(ddlFilterYear.SelectedValue))
            {
                if (!string.IsNullOrEmpty(whereClause)) whereClause += " AND ";
                whereClause += $"YEAR(EnrollmentDate) = {ddlFilterYear.SelectedValue}";
            }

            // Search by Name or Roll Number
            if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                if (!string.IsNullOrEmpty(whereClause)) whereClause += " AND ";
                string searchText = txtSearch.Text.Trim().Replace("'", "''");
                whereClause += $"(StudentName LIKE '%{searchText}%' OR RollNumber LIKE '%{searchText}%')";
            }

            return whereClause;
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            ddlFilterCourse.SelectedIndex = 0;
            ddlFilterYear.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            lblMessage.Visible = false;
            BindGridView();
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentEnrollment.aspx");
        }

        protected void gvStudents_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStudents.PageIndex = e.NewPageIndex;
            BindGridView();
        }

        protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindGridView();
        }

        protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindGridView();
        }

        protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvStudents.Rows[e.RowIndex];

                string studentID = gvStudents.DataKeys[e.RowIndex].Value.ToString();
                string studentName = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
                string rollNumber = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
                string course = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();
                string enrollmentDate = ((TextBox)row.Cells[4].Controls[0]).Text.Trim();
                string emailID = ((TextBox)row.Cells[5].Controls[0]).Text.Trim();
                string mobileNumber = ((TextBox)row.Cells[6].Controls[0]).Text.Trim();

                // Validation
                if (string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(rollNumber) ||
                    string.IsNullOrEmpty(course) || string.IsNullOrEmpty(emailID) ||
                    string.IsNullOrEmpty(mobileNumber))
                {
                    ShowMessage("All fields are required!", "error");
                    return;
                }

                // Check if roll number exists for other students
                if (DatabaseHelper.IsRollNumberExists(rollNumber, studentID))
                {
                    ShowMessage("Roll Number already exists for another student!", "error");
                    return;
                }

                string query = @"UPDATE Students 
                               SET StudentName = @StudentName, 
                                   RollNumber = @RollNumber, 
                                   Course = @Course, 
                                   EnrollmentDate = @EnrollmentDate, 
                                   EmailID = @EmailID, 
                                   MobileNumber = @MobileNumber,
                                   ModifiedDate = GETDATE()
                               WHERE StudentID = @StudentID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@StudentID", studentID),
                    new SqlParameter("@StudentName", studentName),
                    new SqlParameter("@RollNumber", rollNumber),
                    new SqlParameter("@Course", course),
                    new SqlParameter("@EnrollmentDate", Convert.ToDateTime(enrollmentDate)),
                    new SqlParameter("@EmailID", emailID),
                    new SqlParameter("@MobileNumber", mobileNumber)
                };

                bool result = DatabaseHelper.ExecuteNonQueryWithDataSet(query, parameters);

                if (result)
                {
                    ShowMessage("Student record updated successfully!", "success");
                    gvStudents.EditIndex = -1;
                    BindGridView();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating record: " + ex.Message, "error");
            }
        }

        protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string studentID = gvStudents.DataKeys[e.RowIndex].Value.ToString();

                string query = "DELETE FROM Students WHERE StudentID = @StudentID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@StudentID", studentID)
                };

                bool result = DatabaseHelper.ExecuteNonQueryWithDataSet(query, parameters);

                if (result)
                {
                    ShowMessage("Student record deleted successfully!", "success");
                    BindGridView();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting record: " + ex.Message, "error");
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.CssClass = type == "success" ? "message success-message" : "message error-message";
        }
    }
}