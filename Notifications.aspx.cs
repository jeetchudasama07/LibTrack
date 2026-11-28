
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibTrack
{
    public partial class Notifications : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadNotifications();
            }
        }

        private void LoadNotifications()
        {
            // Get the currently logged-in student's ID.
            if (Session["StudentID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int studentID = Convert.ToInt32(Session["StudentID"]);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        NotificationID,
                        Title,
                        Message,
                        NotificationDate,
                        IsRead
                    FROM dbo.Notifications
                    WHERE StudentID = @StudentID
                    ORDER BY NotificationDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Count unread notifications.
                        int unreadCount = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            if (!Convert.IsDBNull(row["IsRead"]) &&
                                !Convert.ToBoolean(row["IsRead"]))
                            {
                                unreadCount++;
                            }
                        }

                        lblUnreadCount.Text = unreadCount.ToString();

                        // Display notifications.
                        rptNotifications.DataSource = dt;
                        rptNotifications.DataBind();

                        // Show empty message if there are no records.
                        pnlNoNotifications.Visible = dt.Rows.Count == 0;
                    }
                }
            }
        }

        // Apply unread styling.
        protected string GetNotificationCss(object isRead)
        {
            if (isRead == DBNull.Value || !Convert.ToBoolean(isRead))
            {
                return "full-notification unread";
            }

            return "full-notification";
        }
    }
}
