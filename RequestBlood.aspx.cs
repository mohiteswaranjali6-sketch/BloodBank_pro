using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class RequestBlood : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Login check
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadBloodGroups();
            }
        }

        // 🔵 LOAD BLOOD GROUPS
        void LoadBloodGroups()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = "SELECT blood_group_id, group_name FROM blood_groups";
                SqlCommand cmd = new SqlCommand(q, con);

                ddlBlood.DataSource = cmd.ExecuteReader();
                ddlBlood.DataTextField = "group_name";
                ddlBlood.DataValueField = "blood_group_id";
                ddlBlood.DataBind();
            }
        }

        protected void btnRequest_Click(object sender, EventArgs e)
        {
            if (txtUnits.Text == "")
            {
                lblMsg.Text = "Enter units";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int units = Convert.ToInt32(txtUnits.Text);

            if (units <= 0 || units > 5)
            {
                lblMsg.Text = "Units must be between 1 and 5";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // 🔍 CHECK PENDING REQUEST
                string pendingCheck = @"
                    SELECT COUNT(*)
                    FROM blood_requests
                    WHERE user_id = @id
                    AND status = 'Pending'";

                SqlCommand pendingCmd = new SqlCommand(pendingCheck, con);
                pendingCmd.Parameters.AddWithValue("@id", Session["UserID"]);

                int pending = Convert.ToInt32(pendingCmd.ExecuteScalar());

                if (pending > 0)
                {
                    lblMsg.Text = "You already have a pending request";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // ✅ INSERT REQUEST
                string q = @"
                    INSERT INTO blood_requests
                    (user_id, blood_group_id, units_required, status)
                    VALUES
                    (@u, @bg, @units, 'Pending')";

                SqlCommand cmd = new SqlCommand(q, con);

                cmd.Parameters.AddWithValue("@u", Session["UserID"]);
                cmd.Parameters.AddWithValue("@bg", ddlBlood.SelectedValue);
                cmd.Parameters.AddWithValue("@units", units);

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Request submitted successfully";
                lblMsg.ForeColor = System.Drawing.Color.Green;

                txtUnits.Text = "";
            }
        }
    }
}