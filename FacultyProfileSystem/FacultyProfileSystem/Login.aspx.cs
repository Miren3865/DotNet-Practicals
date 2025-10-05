using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace FacultyProfileSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is already logged in
                if (Session["Username"] != null)
                {
                    Response.Redirect("~/AddFaculty.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (ValidateUser(username, password))
            {
                // Set session variables
                Session["Username"] = username;
                Session.Timeout = 30; // 30 minutes

                // Redirect to main page
                Response.Redirect("~/AddFaculty.aspx");
            }
            else
            {
                // Show error message
                pnlError.Visible = true;
                lblError.Text = "Invalid username or password. Please try again.";
            }
        }

        private bool ValidateUser(string username, string password)
        {
            bool isValid = false;
            string connectionString = ConfigurationManager.ConnectionStrings["FacultyDBConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    isValid = count > 0;
                }
                catch (Exception ex)
                {
                    pnlError.Visible = true;
                    lblError.Text = "Database error: " + ex.Message;
                }
            }

            return isValid;
        }
    }
}