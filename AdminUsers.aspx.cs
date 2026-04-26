using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class AdminUsers : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Admin security
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"
                    SELECT u.user_id,
                           u.name,
                           u.email,
                           u.age,
                           bg.group_name,
                           hs.health_name,
                           r.role_name
                    FROM users u
                    INNER JOIN blood_groups bg
                        ON u.blood_group_id = bg.blood_group_id
                    INNER JOIN health_status hs
                        ON u.health_id = hs.health_id
                    INNER JOIN roles r
                        ON u.role_id = r.role_id";

                SqlDataAdapter da = new SqlDataAdapter(q, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }
    }
}