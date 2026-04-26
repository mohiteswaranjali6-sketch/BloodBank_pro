using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BloodBank_Pro
{
    public partial class Reports : System.Web.UI.Page
    {
        // ✅ Use web.config connection
        string cs = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Admin security
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }
        }

        void LoadReport(string query)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvReport.DataSource = dt;
                gvReport.DataBind();
            }
        }

        // 📊 USERS REPORT
        protected void btnUsers_Click(object sender, EventArgs e)
        {
            string q = @"SELECT user_id, name, email, phone, age 
                         FROM users 
                         ORDER BY user_id DESC";

            LoadReport(q);
        }

        // 📊 REQUESTS REPORT
        protected void btnRequests_Click(object sender, EventArgs e)
        {
            string q = @"SELECT r.request_id,
                                u.name,
                                bg.group_name,
                                r.units_required,
                                r.status,
                                r.request_date
                         FROM blood_requests r
                         INNER JOIN users u ON r.user_id = u.user_id
                         INNER JOIN blood_groups bg ON r.blood_group_id = bg.blood_group_id
                         ORDER BY r.request_id DESC";

            LoadReport(q);
        }
    }
}