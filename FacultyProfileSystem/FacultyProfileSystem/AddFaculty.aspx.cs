using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;

namespace FacultyProfileSystem
{
    public partial class AddFaculty : System.Web.UI.Page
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
                GenerateEmployeeID();
            }
        }

        private void GenerateEmployeeID()
        {
            // Generate Employee ID based on initials and timestamp
            string employeeID = "EMP" + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtEmployeeID.Text = employeeID;

            // Store in ViewState to maintain across postbacks
            ViewState["EmployeeID"] = employeeID;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    // Get form values
                    string employeeID = txtEmployeeID.Text.Trim();
                    string fullName = txtFullName.Text.Trim();
                    string department = ddlDepartment.SelectedValue;
                    string qualification = ddlQualification.SelectedValue;
                    string specialization = txtSpecialization.Text.Trim();
                    int experience = int.Parse(txtExperience.Text.Trim());
                    string email = txtEmail.Text.Trim();
                    string mobile = txtMobile.Text.Trim();

                    // Store in session for potential use
                    Session["LastFacultyAdded"] = fullName;

                    // Insert into database
                    if (InsertFaculty(employeeID, fullName, department, qualification, specialization, experience, email, mobile))
                    {
                        pnlSuccess.Visible = true;
                        pnlError.Visible = false;
                        lblSuccess.Text = "Faculty member added successfully! Employee ID: " + employeeID;

                        // Clear form and generate new Employee ID
                        ClearForm();
                        GenerateEmployeeID();
                    }
                    else
                    {
                        pnlSuccess.Visible = false;
                        pnlError.Visible = true;
                        lblError.Text = "Failed to add faculty member. Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    pnlSuccess.Visible = false;
                    pnlError.Visible = true;
                    lblError.Text = "Error: " + ex.Message;
                }
            }
        }

        private bool InsertFaculty(string employeeID, string fullName, string department, string qualification,
                                   string specialization, int experience, string email, string mobile)
        {
            bool success = false;
            string connectionString = ConfigurationManager.ConnectionStrings["FacultyDBConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Faculty (EmployeeID, FullName, Department, HighestQualification, 
                               Specialization, Experience, EmailID, MobileNumber, CreatedDate) 
                               VALUES (@EmployeeID, @FullName, @Department, @Qualification, 
                               @Specialization, @Experience, @Email, @Mobile, @CreatedDate)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Department", department);
                cmd.Parameters.AddWithValue("@Qualification", qualification);
                cmd.Parameters.AddWithValue("@Specialization", specialization);
                cmd.Parameters.AddWithValue("@Experience", experience);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Mobile", mobile);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    success = rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627) // Duplicate key error
                    {
                        throw new Exception("Employee ID already exists. Please try again.");
                    }
                    else
                    {
                        throw new Exception("Database error: " + ex.Message);
                    }
                }
            }

            return success;
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearForm();
            GenerateEmployeeID();
            pnlSuccess.Visible = false;
            pnlError.Visible = false;
        }

        private void ClearForm()
        {
            txtFullName.Text = string.Empty;
            ddlDepartment.SelectedIndex = 0;
            ddlQualification.SelectedIndex = 0;
            txtSpecialization.Text = string.Empty;
            txtExperience.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMobile.Text = string.Empty;
        }
    }
}