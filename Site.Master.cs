using System;

namespace BloodBank_Pro
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔹 Default hide all
            liRegister.Visible = false;
            liLogin.Visible = false;
            liUserDashboard.Visible = false;
            liAdminDashboard.Visible = false;
            liAdminUsers.Visible = false;
            liAdminDonors.Visible = false;
            liAdminRequests.Visible = false;
            liAdminReports.Visible = false;
            liLogout.Visible = false;

            // 🔹 Not logged in
            if (Session["UserID"] == null)
            {
                liRegister.Visible = true;
                liLogin.Visible = true;
            }
            else
            {
                liLogout.Visible = true;

                if (Session["UserRole"].ToString() == "User")
                {
                    liUserDashboard.Visible = true;
                }

                if (Session["UserRole"].ToString() == "Admin")
                {
                    liAdminDashboard.Visible = true;
                    liAdminUsers.Visible = true;
                    liAdminDonors.Visible = true;
                    liAdminRequests.Visible = true;
                    liAdminReports.Visible = true;
                }
            }
        }
    }
}