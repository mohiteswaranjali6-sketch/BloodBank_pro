using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class AdminDonations : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Role check
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadDonations();
            }
        }

        void LoadDonations()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"
                    SELECT d.donation_id,
                           u.name,
                           bg.group_name,
                           d.donation_date,
                           d.status
                    FROM donations d
                    INNER JOIN users u
                        ON d.user_id = u.user_id
                    INNER JOIN blood_groups bg
                        ON u.blood_group_id = bg.blood_group_id
                    ORDER BY d.donation_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDonations.DataSource = dt;
                gvDonations.DataBind();
            }
        }
    }
}