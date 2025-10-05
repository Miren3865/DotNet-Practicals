using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using StudentManagementSystem.DAL;

namespace StudentManagementSystem
{
    public partial class StudentEnrollment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set default enrollment date to today
                txtEnrollmentDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                // Restore form data from session if available
                RestoreFormData();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    // Generate unique StudentID
                    string studentID = DatabaseHelper.GenerateStudentID(txtStudentName.Text);

                    // Insert query
                    string query = @"INSERT INTO Students (StudentID, StudentName, RollNumber, Course, EnrollmentDate, EmailID, MobileNumber) 
                                   VALUES (@StudentID, @StudentName, @RollNumber, @Course, @EnrollmentDate, @EmailID, @MobileNumber)";

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@StudentID", studentID),
                        new SqlParameter("@StudentName", txtStudentName.Text.Trim()),
                        new SqlParameter("@RollNumber", txtRollNumber.Text.Trim()),
                        new SqlParameter("@Course", ddlCourse.SelectedValue),
                        new SqlParameter("@EnrollmentDate", Convert.ToDateTime(txtEnrollmentDate.Text)),
                        new SqlParameter("@EmailID", txtEmailID.Text.Trim()),
                        new SqlParameter("@MobileNumber", txtMobileNumber.Text.Trim())
                    };

                    bool result = DatabaseHelper.ExecuteNonQueryWithDataSet(query, parameters);

                    if (result)
                    {
                        lblMessage.Text = $"Student enrolled successfully! Student ID: {studentID}";
                        lblMessage.Visible = true;
                        lblMessage.CssClass = "success-message";

                        // Clear form
                        ClearForm();

                        // Clear session
                        ClearSessionData();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.Visible = true;
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
            ClearSessionData();
            lblMessage.Visible = false;
        }

        protected void btnViewDashboard_Click(object sender, EventArgs e)
        {
            // Save form data to session before navigation
            SaveFormDataToSession();

            // Redirect to admin dashboard
            Response.Redirect("AdminDashboard.aspx");
        }

        protected void cvRollNumber_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Check if roll number already exists
            args.IsValid = !DatabaseHelper.IsRollNumberExists(args.Value);
        }

        private void ClearForm()
        {
            txtStudentName.Text = string.Empty;
            txtRollNumber.Text = string.Empty;
            ddlCourse.SelectedIndex = 0;
            txtEnrollmentDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtEmailID.Text = string.Empty;
            txtMobileNumber.Text = string.Empty;
        }

        private void SaveFormDataToSession()
        {
            Session["StudentName"] = txtStudentName.Text;
            Session["RollNumber"] = txtRollNumber.Text;
            Session["Course"] = ddlCourse.SelectedValue;
            Session["EnrollmentDate"] = txtEnrollmentDate.Text;
            Session["EmailID"] = txtEmailID.Text;
            Session["MobileNumber"] = txtMobileNumber.Text;
        }

        private void RestoreFormData()
        {
            if (Session["StudentName"] != null)
            {
                txtStudentName.Text = Session["StudentName"].ToString();
                txtRollNumber.Text = Session["RollNumber"].ToString();
                ddlCourse.SelectedValue = Session["Course"].ToString();
                txtEnrollmentDate.Text = Session["EnrollmentDate"].ToString();
                txtEmailID.Text = Session["EmailID"].ToString();
                txtMobileNumber.Text = Session["MobileNumber"].ToString();
            }
        }

        private void ClearSessionData()
        {
            Session.Remove("StudentName");
            Session.Remove("RollNumber");
            Session.Remove("Course");
            Session.Remove("EnrollmentDate");
            Session.Remove("EmailID");
            Session.Remove("MobileNumber");
        }
    }
}