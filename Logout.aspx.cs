using System;
using System.Data.SqlClient;
namespace BloodBank_Pro
{

    public partial class Logout :
    System.Web.UI.Page
    {

        protected void Page_Load(object sender,
        EventArgs e)
        {

            Session.Clear();

            Response.Redirect("Default.aspx");

        }

    }

}