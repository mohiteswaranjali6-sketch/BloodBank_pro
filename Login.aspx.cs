using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class Login : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "" || txtPassword.Text == "")
            {
                lblMsg.Text = "Enter email and password";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"
                    SELECT u.user_id,
                           u.name,
                           r.role_name,
                           bg.group_name
                    FROM users u
                    INNER JOIN roles r
                        ON u.role_id = r.role_id
                    INNER JOIN blood_groups bg
                        ON u.blood_group_id = bg.blood_group_id
                    WHERE u.email = @e
                      AND u.password = @p";

                SqlCommand cmd = new SqlCommand(q, con);

                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // ✅ SESSION SET
                    Session["UserID"] = reader["user_id"];
                    Session["UserName"] = reader["name"].ToString();
                    Session["UserRole"] = reader["role_name"].ToString();
                    Session["BloodGroup"] = reader["group_name"].ToString();

                    // ✅ REDIRECT BASED ON ROLE
                    if (Session["UserRole"].ToString() == "Admin")
                    {
                        Response.Redirect("AdminDashboard.aspx");
                    }
                    else
                    {
                        Response.Redirect("UserDashboard.aspx");
                    }
                }
                else
                {
                    lblMsg.Text = "Invalid Login";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}