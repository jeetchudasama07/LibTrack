using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibTrack
{
    public partial class AdminNotifications : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAll();
            }
        }

        // Load summary and announcement list.
        private void BindAll()
        {
            BindSummary();
            BindAnnouncements();
        }

        // Load notification statistics.
        private void BindSummary()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        (
                            SELECT COUNT(*)
                            FROM
                            (
                                SELECT Title, Message, NotificationDate
                                FROM dbo.Notifications
                                GROUP BY Title, Message, NotificationDate
                            ) AS Announcements
                        ) AS TotalCount,

                        (
                            SELECT COUNT(*)
                            FROM dbo.Notifications
                            WHERE IsRead = 0
                        ) AS UnreadCount,

                        (
                            SELECT COUNT(*)
                            FROM
                            (
                                SELECT Title, Message, NotificationDate
                                FROM dbo.Notifications
                                WHERE NotificationDate >=
                                    DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
                                GROUP BY Title, Message, NotificationDate
                            ) AS MonthlyAnnouncements
                        ) AS MonthlyCount";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotal.Text = Convert.ToString(reader["TotalCount"]);
                            lblUnread.Text = Convert.ToString(reader["UnreadCount"]);
                            lblSentMonth.Text = Convert.ToString(reader["MonthlyCount"]);
                        }
                    }
                }
            }
        }

        // Display one row per published announcement.
        private void BindAnnouncements()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        Title,
                        Message,
                        NotificationDate,
                        COUNT(*) AS RecipientCount,
                        SUM(CASE WHEN IsRead = 0 THEN 1 ELSE 0 END) AS UnreadCount
                    FROM dbo.Notifications
                    GROUP BY Title, Message, NotificationDate
                    ORDER BY NotificationDate DESC";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    rptAnnouncements.DataSource = dt;
                    rptAnnouncements.DataBind();

                    pnlNoAnnouncements.Visible = dt.Rows.Count == 0;
                }
            }
        }

        // Open the announcement form.
        protected void btnNewNotification_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            txtTitle.Text = "";
            txtMessage.Text = "";

            pnlCompose.Visible = true;
        }

        // Publish announcement to all registered students.
        protected void btnPublish_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(message))
            {
                ShowMessage("Please enter both title and message.", false);
                pnlCompose.Visible = true;
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // One timestamp is shared by all student records
                        // so the admin list displays one announcement.
                        string query = @"
                            DECLARE @PublishedDate DATETIME = GETDATE();

                            INSERT INTO dbo.Notifications
                                (StudentID, Title, Message, NotificationDate, IsRead)
                            SELECT
                                StudentID,
                                @Title,
                                @Message,
                                @PublishedDate,
                                0
                            FROM dbo.Students;";

                        using (SqlCommand cmd =
                            new SqlCommand(query, con, transaction))
                        {
                            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150)
                                .Value = title;

                            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000)
                                .Value = message;

                            int recipients = cmd.ExecuteNonQuery();

                            if (recipients == 0)
                            {
                                transaction.Rollback();
                                ShowMessage(
                                    "No registered students found. The announcement was not published.",
                                    false);

                                pnlCompose.Visible = true;
                                return;
                            }
                        }

                        transaction.Commit();

                        pnlCompose.Visible = false;
                        txtTitle.Text = "";
                        txtMessage.Text = "";

                        ShowMessage(
                            "Notification published successfully to " +
                            "the registered students.",
                            true);

                        BindAll();
                    }
                    catch
                    {
                        transaction.Rollback();
                        ShowMessage(
                            "Unable to publish the notification. Please try again.",
                            false);

                        pnlCompose.Visible = true;
                    }
                }
            }
        }

        // Close the form.
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtTitle.Text = "";
            txtMessage.Text = "";
            pnlCompose.Visible = false;
            lblMessage.Text = "";
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
