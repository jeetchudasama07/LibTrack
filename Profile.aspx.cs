using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace LibTrack
{
    public partial class Profile : System.Web.UI.Page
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
                BindProfile();
                BindLibraryActivity();
                BindCurrentBook();
                BindCurrentSeat();
            }
        }


        // ==========================================
        // PERSONAL INFORMATION
        // ==========================================

        private void BindProfile()
        {
            string query = @"
                SELECT
                    StudentID,
                    StudentName,
                    Email,
                    Department
                FROM dbo.Students
                WHERE StudentID = @StudentID";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = Convert.ToString(reader["StudentName"]);

                        lblProfileName.Text = name;
                        lblFullName.Text = name;

                        lblStudentID.Text =
                            Convert.ToString(reader["StudentID"]);

                        lblEmail.Text =
                            Convert.ToString(reader["Email"]);

                        lblDepartment.Text =
                            Convert.ToString(reader["Department"]);

                        // Generate initials for the profile avatar.
                        string[] nameParts = name.Trim().Split(
                            new char[] { ' ' },
                            StringSplitOptions.RemoveEmptyEntries);

                        string initials = "";

                        if (nameParts.Length > 0)
                        {
                            initials += nameParts[0][0];

                            if (nameParts.Length > 1)
                            {
                                initials += nameParts[nameParts.Length - 1][0];
                            }
                        }

                        lblAvatar.Text = initials.ToUpper();
                    }
                    else
                    {
                        Response.Redirect("~/Login.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
            }
        }


        // ==========================================
        // LIBRARY STATISTICS
        // ==========================================

        private void BindLibraryActivity()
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
                     AND Status = 'Booked') AS ActiveBookings,

                    (SELECT COUNT(*)
                     FROM dbo.BookIssues
                     WHERE StudentID = @StudentID
                     AND Status = 'Returned') AS BooksRead";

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

                        lblActiveBookings.Text =
                            Convert.ToString(reader["ActiveBookings"]);

                        lblBooksRead.Text =
                            Convert.ToString(reader["BooksRead"]);
                    }
                }
            }
        }


        // ==========================================
        // CURRENTLY ISSUED BOOK
        // ==========================================

        private void BindCurrentBook()
        {
            string query = @"
                SELECT TOP 1
                    b.Title,
                    bi.DueDate
                FROM dbo.BookIssues bi

                INNER JOIN dbo.Books b
                    ON bi.BookID = b.BookID

                WHERE bi.StudentID = @StudentID
                AND bi.Status = 'Issued'

                ORDER BY bi.IssueDate DESC, bi.IssueID DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        pnlCurrentBook.Visible = true;
                        lblNoCurrentBook.Visible = false;

                        lblCurrentBook.Text =
                            Convert.ToString(reader["Title"]);

                        lblBookDueDate.Text =
                            Convert.ToDateTime(reader["DueDate"])
                                .ToString("dd MMM yyyy");
                    }
                    else
                    {
                        pnlCurrentBook.Visible = false;
                        lblNoCurrentBook.Visible = true;
                    }
                }
            }
        }


        // ==========================================
        // CURRENT SEAT BOOKING
        // ==========================================

        private void BindCurrentSeat()
        {
            string query = @"
                SELECT TOP 1

                    s.SeatNumber,
                    sb.BookingDate,
                    sb.StartTime,
                    sb.EndTime

                FROM dbo.SeatBookings sb

                INNER JOIN dbo.Seats s
                    ON sb.SeatID = s.SeatID

                WHERE sb.StudentID = @StudentID
                AND sb.Status = 'Booked'
                AND
                (
                    sb.BookingDate > CAST(GETDATE() AS DATE)

                    OR
                    (
                        sb.BookingDate = CAST(GETDATE() AS DATE)
                        AND sb.EndTime > CAST(GETDATE() AS TIME)
                    )
                )

                ORDER BY sb.BookingDate, sb.StartTime";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        pnlCurrentSeat.Visible = true;
                        lblNoCurrentSeat.Visible = false;

                        lblCurrentSeat.Text =
                            "Seat " + Convert.ToString(reader["SeatNumber"]);

                        DateTime bookingDate =
                            Convert.ToDateTime(reader["BookingDate"]);

                        TimeSpan startTime =
                            (TimeSpan)reader["StartTime"];

                        TimeSpan endTime =
                            (TimeSpan)reader["EndTime"];

                        lblSeatDate.Text =
                            bookingDate.ToString("dd MMM yyyy") +
                            " | " +
                            DateTime.Today.Add(startTime).ToString("hh:mm tt") +
                            " - " +
                            DateTime.Today.Add(endTime).ToString("hh:mm tt");
                    }
                    else
                    {
                        pnlCurrentSeat.Visible = false;
                        lblNoCurrentSeat.Visible = true;
                    }
                }
            }
        }
    }
}
