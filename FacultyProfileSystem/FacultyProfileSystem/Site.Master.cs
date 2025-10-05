using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FacultyProfileSystem
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set current year in footer
                lblYear.Text = DateTime.Now.Year.ToString();

                // Check if user is logged in
                if (Session["Username"] != null)
                {
                    pnlWelcome.Visible = true;
                    pnlNavigation.Visible = true;
                    lblUsername.Text = Session["Username"].ToString();

                    // Highlight active page in navigation
                    HighlightActivePage();
                }
                else
                {
                    pnlWelcome.Visible = false;
                    pnlNavigation.Visible = false;
                }
            }
        }

        private void HighlightActivePage()
        {
            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

            // Remove active class from all links
            lnkAddFaculty.CssClass = "";
            lnkViewFaculty.CssClass = "";

            // Add active class to current page link
            switch (currentPage.ToLower())
            {
                case "addfaculty.aspx":
                    lnkAddFaculty.CssClass = "active";
                    break;
                case "viewfaculty.aspx":
                    lnkViewFaculty.CssClass = "active";
                    break;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // Clear all session data
            Session.Clear();
            Session.Abandon();

            // Redirect to login page
            Response.Redirect("~/Login.aspx");
        }
    }
}