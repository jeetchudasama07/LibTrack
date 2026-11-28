using System;
using System.Configuration;
using System.Data.SqlClient;

namespace LibTrack
{
    public partial class DatabaseTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    Response.Write("<h2>Database Connected Successfully!</h2>");
                    Response.Write("<p>LibTrackDB connection is working.</p>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<h2>Database Connection Failed!</h2>");
                Response.Write("<p>" + Server.HtmlEncode(ex.Message) + "</p>");
            }
        }
    }
}