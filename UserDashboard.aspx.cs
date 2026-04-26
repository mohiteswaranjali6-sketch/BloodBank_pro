using System;

namespace BloodBank_Pro
{
    public partial class UserDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Session check
            if (Session["UserID"] == null || Session["UserRole"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            // 🔐 Prevent Admin access
            if (Session["UserRole"].ToString() == "Admin")
            {
                Response.Redirect("AdminDashboard.aspx");
            }

            if (!IsPostBack)
            {
                if (Session["UserName"] != null)
                {
                    lblName.Text = Session["UserName"].ToString();
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }
    }
}