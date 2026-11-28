using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibTrack
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Admin")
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
        // LOAD ALL DASHBOARD DATA
        // ==========================================

        private void BindDashboard()
        {
            BindStatistics();
            BindRecentIssues();
            BindRecentActivity();
        }


        // ==========================================
        // DASHBOARD STATISTICS
        // ==========================================

        private void BindStatistics()
        {
            string query = @"
                SELECT

                    (SELECT COUNT(*)
                     FROM dbo.Students) AS TotalStudents,

                    (SELECT COUNT(*)
                     FROM dbo.Books) AS TotalBooks,

                    (SELECT COUNT(*)
                     FROM dbo.BookIssues
                     WHERE Status = 'Issued') AS BooksIssued,

                    (SELECT COUNT(*)
                     FROM dbo.SeatBookings
                     WHERE BookingDate = CAST(GETDATE() AS DATE)
                     AND Status = 'Booked') AS TodaySeats";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalStudents.Text =
                            Convert.ToString(reader["TotalStudents"]);

                        lblTotalBooks.Text =
                            Convert.ToString(reader["TotalBooks"]);

                        lblBooksIssued.Text =
                            Convert.ToString(reader["BooksIssued"]);

                        lblTodaySeats.Text =
                            Convert.ToString(reader["TodaySeats"]);
                    }
                }
            }
        }


        // ==========================================
        // RECENT BOOK ISSUES
        // ==========================================

        private void BindRecentIssues()
        {
            string query = @"
                SELECT TOP 5

                    s.StudentName,
                    b.Title,
                    bi.IssueDate,

                    CASE
                        WHEN bi.Status = 'Issued'
                             AND bi.DueDate < CAST(GETDATE() AS DATE)
                        THEN 'Overdue'
                        ELSE bi.Status
                    END AS DisplayStatus

                FROM dbo.BookIssues bi

                INNER JOIN dbo.Students s
                    ON bi.StudentID = s.StudentID

                INNER JOIN dbo.Books b
                    ON bi.BookID = b.BookID

                ORDER BY bi.IssueID DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                gvRecentIssues.DataSource = dt;
                gvRecentIssues.DataBind();
            }
        }


        // ==========================================
        // RECENT ACTIVITY
        // ==========================================

        private void BindRecentActivity()
        {
            string query = @"
                SELECT TOP 5
                    ActivityText,
                    ActivityDate

                FROM
                (
                    SELECT
                        CASE
                            WHEN bi.Status = 'Returned'
                            THEN s.StudentName + ' returned ' + b.Title

                            WHEN bi.Status = 'Issued'
                            THEN s.StudentName + ' was issued ' + b.Title

                            WHEN bi.Status = 'Rejected'
                            THEN 'Book request rejected for ' + s.StudentName

                            ELSE 'Book issue activity for ' + s.StudentName
                        END AS ActivityText,

                        COALESCE(
                            bi.ReturnDate,
                            bi.IssueDate
                        ) AS ActivityDate,

                        bi.IssueID AS RecordID

                    FROM dbo.BookIssues bi

                    INNER JOIN dbo.Students s
                        ON bi.StudentID = s.StudentID

                    INNER JOIN dbo.Books b
                        ON bi.BookID = b.BookID

                    WHERE bi.IssueDate IS NOT NULL
                       OR bi.ReturnDate IS NOT NULL


                    UNION ALL


                    SELECT
                        s.StudentName + ' booked seat ' + st.SeatNumber
                            AS ActivityText,

                        sb.BookingDate AS ActivityDate,

                        sb.BookingID AS RecordID

                    FROM dbo.SeatBookings sb

                    INNER JOIN dbo.Students s
                        ON sb.StudentID = s.StudentID

                    INNER JOIN dbo.Seats st
                        ON sb.SeatID = st.SeatID

                    WHERE sb.Status = 'Booked'

                ) AS ActivityData

                WHERE ActivityDate IS NOT NULL

                ORDER BY ActivityDate DESC, RecordID DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                rptRecentActivity.DataSource = dt;
                rptRecentActivity.DataBind();

                lblNoActivity.Visible = dt.Rows.Count == 0;
            }
        }


        // ==========================================
        // STATUS STYLING
        // ==========================================

        protected string GetIssueStatusCss(object status)
        {
            string value = Convert.ToString(status);

            if (value == "Returned")
            {
                return "status-badge status-returned";
            }

            if (value == "Overdue" || value == "Rejected")
            {
                return "status-badge status-overdue";
            }

            return "status-badge status-active";
        }
    }
}
