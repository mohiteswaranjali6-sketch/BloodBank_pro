using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class Register : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBloodGroups();
                LoadHealth();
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

        // 🔵 LOAD HEALTH STATUS
        void LoadHealth()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = "SELECT health_id, health_name FROM health_status";
                SqlCommand cmd = new SqlCommand(q, con);

                ddlHealth.DataSource = cmd.ExecuteReader();
                ddlHealth.DataTextField = "health_name";
                ddlHealth.DataValueField = "health_id";
                ddlHealth.DataBind();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" ||
                txtEmail.Text == "" ||
                txtPassword.Text == "" ||
                txtAge.Text == "")
            {
                lblMsg.Text = "Fill all fields";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int age = Convert.ToInt32(txtAge.Text);

            if (age < 18 || age > 60)
            {
                lblMsg.Text = "Age must be between 18 and 60";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // 🔍 CHECK EMAIL EXISTS
                string check = "SELECT COUNT(*) FROM users WHERE email=@e";
                SqlCommand checkCmd = new SqlCommand(check, con);
                checkCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());

                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    lblMsg.Text = "Email already exists";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // ✅ INSERT USER (role_id = 2 → User)
                string q = @"
                    INSERT INTO users
                    (name, email, password, phone, age, blood_group_id, health_id, role_id)
                    VALUES
                    (@n, @e, @p, @ph, @a, @bg, @h, 2)";

                SqlCommand cmd = new SqlCommand(q, con);

                cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@bg", ddlBlood.SelectedValue);
                cmd.Parameters.AddWithValue("@h", ddlHealth.SelectedValue);

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Registration Successful";
                lblMsg.ForeColor = System.Drawing.Color.Green;

                // CLEAR FIELDS
                txtName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                txtPhone.Text = "";
                txtAge.Text = "";
            }
        }
    }
}