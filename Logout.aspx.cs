using System;
using System.Web;
using System.Web.UI;

namespace LibTrack
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent cached pages from being displayed after logout.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            // Remove all session data.
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();

            // Redirect to login page.
            Response.Redirect(ResolveUrl("~/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}