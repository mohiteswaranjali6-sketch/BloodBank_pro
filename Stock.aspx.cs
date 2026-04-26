using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;

namespace BloodBank_Pro
{
    public partial class Stock : System.Web.UI.Page
    {
        string cs = ConfigurationManager
                    .ConnectionStrings["con"]
                    .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStock();
            }
        }

        void LoadStock()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"
                    SELECT bg.group_name,
                           bs.units_available
                    FROM blood_stock bs
                    INNER JOIN blood_groups bg
                        ON bs.blood_group_id = bg.blood_group_id
                    ORDER BY bg.group_name";

                SqlCommand cmd = new SqlCommand(q, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string group = reader["group_name"].ToString();
                    int units = Convert.ToInt32(reader["units_available"]);

                    HtmlGenericControl col = new HtmlGenericControl("div");
                    col.Attributes["class"] = "col-md-3 mb-4";

                    string badge;

                    if (units > 0)
                    {
                        badge = "<span class='badge badge-success p-2'>Available</span>";
                    }
                    else
                    {
                        badge = "<span class='badge badge-danger p-2'>Out of Stock</span>";
                    }

                    col.InnerHtml = $@"
                        <div class='card shadow text-center'>
                            <div class='card-body'>
                                <h3 class='text-danger'>{group}</h3>
                                <h4>{units} Units</h4>
                                {badge}
                            </div>
                        </div>";

                    stockContainer.Controls.Add(col);
                }
            }
        }
    }
}