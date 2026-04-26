using System;
using System.Data.SqlClient;
using System.Configuration;

namespace BloodBank_Pro
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        // ✅ SOMEE CONNECTION (web.config madhun)
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCharts();
            }
        }

        void LoadCharts()
        {
            string stockLabels = "";
            string stockData = "";

            string monthLabels = "";
            string monthData = "";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // 📊 STOCK DATA
                string q1 = @"SELECT bg.group_name, bs.units_available
                              FROM blood_stock bs
                              INNER JOIN blood_groups bg 
                              ON bs.blood_group_id = bg.blood_group_id";

                SqlCommand cmd1 = new SqlCommand(q1, con);
                SqlDataReader dr1 = cmd1.ExecuteReader();

                while (dr1.Read())
                {
                    stockLabels += "'" + dr1["group_name"].ToString() + "',";
                    stockData += dr1["units_available"].ToString() + ",";

                    int units = Convert.ToInt32(dr1["units_available"]);
                    if (units < 5)
                    {
                        lblAlert.Text += "⚠ Low Stock: " + dr1["group_name"] + "<br/>";
                    }
                }
                dr1.Close();

                // 📈 MONTHLY DONATIONS
                string q2 = @"SELECT MONTH(donation_date) as m, COUNT(*) as total
                              FROM donors
                              GROUP BY MONTH(donation_date)
                              ORDER BY m";

                SqlCommand cmd2 = new SqlCommand(q2, con);
                SqlDataReader dr2 = cmd2.ExecuteReader();

                while (dr2.Read())
                {
                    int month = Convert.ToInt32(dr2["m"]);

                    string monthName = System.Globalization
                        .CultureInfo.CurrentCulture
                        .DateTimeFormat
                        .GetMonthName(month);

                    monthLabels += "'" + monthName + "',";
                    monthData += dr2["total"].ToString() + ",";
                }
                dr2.Close();
            }

            string script = $@"
                stockLabels = [{stockLabels}];
                stockData = [{stockData}];

                monthLabels = [{monthLabels}];
                monthData = [{monthData}];

                stockChart.data.labels = stockLabels;
                stockChart.data.datasets[0].data = stockData;
                stockChart.update();

                donationChart.data.labels = monthLabels;
                donationChart.data.datasets[0].data = monthData;
                donationChart.update();
            ";

            ClientScript.RegisterStartupScript(this.GetType(), "chart", script, true);
        }
    }
}