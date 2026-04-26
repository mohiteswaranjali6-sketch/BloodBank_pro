using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BloodBank_Pro
{
    public partial class TestDB : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TestConnection();
            }
        }

        void TestConnection()
        {
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["con"]?.ConnectionString;

                if (cs == null)
                {
                    lblMsg.Text = "❌ Connection String NOT FOUND!";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    lblMsg.Text = "✅ Database Connected Successfully!";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "❌ Error: " + ex.Message;
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}