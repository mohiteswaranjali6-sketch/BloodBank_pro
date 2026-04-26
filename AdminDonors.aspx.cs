using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BloodBank_Pro
{
    public partial class AdminDonors : System.Web.UI.Page
    {
        // ✅ Use web.config connection
        string cs = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 SECURITY (only admin)
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadBlood();
                LoadDonors();
            }
        }

        // 🔵 LOAD BLOOD GROUPS
        void LoadBlood()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT blood_group_id, group_name FROM blood_groups", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlBlood.DataSource = dt;
                ddlBlood.DataTextField = "group_name";
                ddlBlood.DataValueField = "blood_group_id";
                ddlBlood.DataBind();
            }
        }

        // 🔵 LOAD DONORS
        void LoadDonors()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT d.donor_id,
                                    d.donor_name,
                                    d.phone,
                                    bg.group_name,
                                    d.donation_date
                             FROM donors d
                             INNER JOIN blood_groups bg 
                             ON d.blood_group_id = bg.blood_group_id
                             ORDER BY d.donor_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDonors.DataSource = dt;
                gvDonors.DataBind();
            }
        }

        // 🔵 ADD DONOR
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // VALIDATION
            if (txtName.Text == "" || txtPhone.Text == "")
            {
                Response.Write("<script>alert('Fill all fields')</script>");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string name = txtName.Text;
                string phone = txtPhone.Text;
                int bg = Convert.ToInt32(ddlBlood.SelectedValue);
                int admin = Convert.ToInt32(Session["UserID"]);

                // 1️⃣ INSERT DONOR
                string q1 = @"INSERT INTO donors(donor_name, phone, blood_group_id, created_by)
                              VALUES(@n, @p, @bg, @a)";

                SqlCommand cmd1 = new SqlCommand(q1, con);
                cmd1.Parameters.AddWithValue("@n", name);
                cmd1.Parameters.AddWithValue("@p", phone);
                cmd1.Parameters.AddWithValue("@bg", bg);
                cmd1.Parameters.AddWithValue("@a", admin);
                cmd1.ExecuteNonQuery();

                // 2️⃣ UPDATE STOCK (+1)
                string q2 = @"UPDATE blood_stock 
                              SET units_available = units_available + 1 
                              WHERE blood_group_id = @bg";

                SqlCommand cmd2 = new SqlCommand(q2, con);
                cmd2.Parameters.AddWithValue("@bg", bg);
                cmd2.ExecuteNonQuery();

                // 3️⃣ STOCK HISTORY
                string q3 = @"INSERT INTO stock_history(blood_group_id, units, type)
                              VALUES(@bg, 1, 'IN')";

                SqlCommand cmd3 = new SqlCommand(q3, con);
                cmd3.Parameters.AddWithValue("@bg", bg);
                cmd3.ExecuteNonQuery();
            }

            // CLEAR FIELDS
            txtName.Text = "";
            txtPhone.Text = "";

            LoadDonors();

            Response.Write("<script>alert('Donor Added & Stock Updated')</script>");
        }
    }
}