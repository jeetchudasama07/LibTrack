using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibTrack
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        private int StudentID
        {
            get
            {
                return Convert.ToInt32(Session["StudentID"]);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Student" ||
                Session["StudentID"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindDashboard();
            }
        }


        // ==========================================
        // LOAD DASHBOARD
        // ==========================================

        private void BindDashboard()
        {
            string studentName = Convert.ToString(Session["StudentName"]);

            lblWelcome.Text = "Good morning, " + studentName;

            BindSummary();
            BindMyBooks();
            BindNotifications();
        }


        // ==========================================
        // SUMMARY CARDS
        // ==========================================

        private void BindSummary()
        {
            string query = @"
                SELECT

                    (SELECT COUNT(*)
                     FROM dbo.BookIssues
                     WHERE StudentID = @StudentID
                     AND Status = 'Issued') AS BooksIssued,

                    (SELECT COUNT(*)
                     FROM dbo.SeatBookings
                     WHERE StudentID = @StudentID
                     AND BookingDate >= CAST(GETDATE() AS DATE)
                     AND Status = 'Booked') AS SeatBookings,

                    (SELECT COUNT(*)
                     FROM dbo.Notifications
                     WHERE StudentID = @StudentID
                     AND IsRead = 0) AS Notifications";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblBooksIssued.Text =
                            Convert.ToString(reader["BooksIssued"]);

                        lblSeatBookings.Text =
                            Convert.ToString(reader["SeatBookings"]);

                        lblNotifications.Text =
                            Convert.ToString(reader["Notifications"]);
                    }
                }
            }
        }


        // ==========================================
        // MY BOOKS
        // ==========================================

        private void BindMyBooks()
        {
            string query = @"
                SELECT TOP 5

                    b.Title,
                    b.Author,
                    bi.IssueDate,
                    bi.DueDate,

                    CASE
                        WHEN bi.DueDate < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'

                        WHEN bi.DueDate <= DATEADD(DAY, 3, CAST(GETDATE() AS DATE))
                            THEN 'Due Soon'

                        ELSE 'Active'
                    END AS DisplayStatus

                FROM dbo.BookIssues bi

                INNER JOIN dbo.Books b
                    ON bi.BookID = b.BookID

                WHERE bi.StudentID = @StudentID
                AND bi.Status = 'Issued'

                ORDER BY bi.IssueDate DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                rptMyBooks.DataSource = dt;
                rptMyBooks.DataBind();

                lblNoBooks.Visible = dt.Rows.Count == 0;
            }
        }


        // ==========================================
        // RECENT NOTIFICATIONS
        // ==========================================

        private void BindNotifications()
        {
            string query = @"
                SELECT TOP 5

                    Title,
                    Message,
                    NotificationDate

                FROM dbo.Notifications

                WHERE StudentID = @StudentID

                ORDER BY NotificationDate DESC, NotificationID DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                rptNotifications.DataSource = dt;
                rptNotifications.DataBind();

                lblNoNotifications.Visible = dt.Rows.Count == 0;
            }
        }


        // ==========================================
        // BOOK STATUS STYLING
        // ==========================================

        protected string GetBookStatusCss(object status)
        {
            string value = Convert.ToString(status);

            if (value == "Overdue")
            {
                return "status-badge status-overdue";
            }

            if (value == "Due Soon")
            {
                return "status-badge status-due";
            }

            return "status-badge status-active";
        }
    }
}
