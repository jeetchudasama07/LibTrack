using System;
using System.Web;
using System.Web.UI;

namespace LibTrack
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser from showing protected pages after logout.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            // Check whether the user is logged in.
            if (Session["UserRole"] == null)
            {
                RedirectToLogin();
                return;
            }

            // Only students can access pages using Site.Master.
            string role = Convert.ToString(Session["UserRole"]);

            if (role != "Student")
            {
                if (role == "Admin")
                {
                    Response.Redirect(
                        ResolveUrl("~/AdminDashboard.aspx"), false);
                }
                else
                {
                    RedirectToLogin();
                    return;
                }

                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void RedirectToLogin()
        {
            Response.Redirect(ResolveUrl("~/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}