using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BloodBank_Pro
{
    public partial class AdminRequests : System.Web.UI.Page
    {
        // ✅ Connection from web.config
        string cs = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Admin security
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadRequests();
            }
        }

        void LoadRequests()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT r.request_id,
                                    u.name,
                                    bg.group_name,
                                    r.units_required,
                                    r.status
                             FROM blood_requests r
                             INNER JOIN users u ON r.user_id = u.user_id
                             INNER JOIN blood_groups bg ON r.blood_group_id = bg.blood_group_id
                             ORDER BY r.request_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRequests.DataSource = dt;
                gvRequests.DataBind();
            }
        }

        protected void gvRequests_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                if (e.CommandName == "approve")
                {
                    int bg = 0;
                    int units = 0;

                    // 🔍 GET REQUEST DATA
                    string getQ = "SELECT blood_group_id, units_required FROM blood_requests WHERE request_id=@id";
                    SqlCommand getCmd = new SqlCommand(getQ, con);
                    getCmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader dr = getCmd.ExecuteReader();
                    if (dr.Read())
                    {
                        bg = Convert.ToInt32(dr["blood_group_id"]);
                        units = Convert.ToInt32(dr["units_required"]);
                    }
                    dr.Close();

                    // 📦 CHECK STOCK
                    string checkQ = "SELECT units_available FROM blood_stock WHERE blood_group_id=@bg";
                    SqlCommand checkCmd = new SqlCommand(checkQ, con);
                    checkCmd.Parameters.AddWithValue("@bg", bg);

                    int available = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (available >= units)
                    {
                        // ✅ UPDATE REQUEST STATUS
                        string q1 = "UPDATE blood_requests SET status='Approved' WHERE request_id=@id";
                        SqlCommand cmd1 = new SqlCommand(q1, con);
                        cmd1.Parameters.AddWithValue("@id", id);
                        cmd1.ExecuteNonQuery();

                        // ➖ DECREASE STOCK
                        string q2 = @"UPDATE blood_stock 
                                      SET units_available = units_available - @u 
                                      WHERE blood_group_id=@bg";

                        SqlCommand cmd2 = new SqlCommand(q2, con);
                        cmd2.Parameters.AddWithValue("@u", units);
                        cmd2.Parameters.AddWithValue("@bg", bg);
                        cmd2.ExecuteNonQuery();
                    }
                    else
                    {
                        Response.Write("<script>alert('Not enough stock');</script>");
                    }
                }

                else if (e.CommandName == "reject")
                {
                    string q = "UPDATE blood_requests SET status='Rejected' WHERE request_id=@id";
                    SqlCommand cmd = new SqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadRequests();
        }
    }
}