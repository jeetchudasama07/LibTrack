using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibTrack
{
    public partial class AdminSeatBookings : System.Web.UI.Page
    {
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;
            }
        }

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
                BindSummary();
                BindSeatBookings();
            }
        }


        // ==========================================
        // SUMMARY CARDS
        // ==========================================

        private void BindSummary()
        {
            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Seats) AS TotalSeats,

                    (SELECT COUNT(*)
                     FROM dbo.SeatBookings
                     WHERE Status = 'Booked') AS BookedSeats,

                    (SELECT COUNT(*)
                     FROM dbo.Seats
                     WHERE Status = 'Available') AS AvailableSeats";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalSeats.Text = reader["TotalSeats"].ToString();
                        lblBookedSeats.Text = reader["BookedSeats"].ToString();
                        lblAvailableSeats.Text = reader["AvailableSeats"].ToString();
                    }
                }
            }
        }


        // ==========================================
        // LOAD BOOKING RECORDS
        // ==========================================

        private void BindSeatBookings()
        {
            string query = @"
                SELECT
                    b.BookingID,
                    b.StudentID,
                    s.StudentName,
                    st.SeatNumber,
                    b.BookingDate,
                    b.StartTime,
                    b.EndTime,
                    b.Status

                FROM dbo.SeatBookings b

                INNER JOIN dbo.Students s
                    ON b.StudentID = s.StudentID

                INNER JOIN dbo.Seats st
                    ON b.SeatID = st.SeatID

                WHERE
                    (
                        @Search = ''
                        OR s.StudentName LIKE '%' + @Search + '%'
                        OR st.SeatNumber LIKE '%' + @Search + '%'
                        OR CAST(b.StudentID AS NVARCHAR(20)) LIKE '%' + @Search + '%'
                    )

                    AND
                    (
                        @Status = 'All'
                        OR b.Status = @Status
                    )

                ORDER BY b.BookingDate DESC, b.StartTime DESC";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                    .Value = txtSearch.Text.Trim();

                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30)
                    .Value = ddlStatusFilter.SelectedValue;

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                gvSeatBookings.DataSource = dt;
                gvSeatBookings.DataBind();
            }
        }


        // ==========================================
        // SEARCH BUTTON
        // ==========================================

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindSeatBookings();
            lblMessage.Text = "";
        }


        // ==========================================
        // BOOKING ACTIONS
        // ==========================================

        protected void gvSeatBookings_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CompleteBooking")
            {
                UpdateBookingStatus(e.CommandArgument.ToString(), "Completed");
            }

            else if (e.CommandName == "CancelBooking")
            {
                UpdateBookingStatus(e.CommandArgument.ToString(), "Cancelled");
            }
        }


        private void UpdateBookingStatus(string bookingID, string newStatus)
        {
            int id;

            if (!int.TryParse(bookingID, out id))
            {
                ShowMessage("Invalid booking record.", false);
                return;
            }

            if (newStatus != "Completed" && newStatus != "Cancelled")
            {
                ShowMessage("Invalid booking status.", false);
                return;
            }

            string query = @"
                UPDATE dbo.SeatBookings
                SET Status = @Status
                WHERE BookingID = @BookingID
                AND Status = 'Booked'";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30)
                    .Value = newStatus;

                cmd.Parameters.Add("@BookingID", SqlDbType.Int)
                    .Value = id;

                con.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    if (newStatus == "Completed")
                    {
                        ShowMessage("Booking marked as completed.", true);
                    }
                    else
                    {
                        ShowMessage("Booking cancelled successfully.", true);
                    }
                }
                else
                {
                    ShowMessage("Booking could not be updated. It may already have been changed.", false);
                }
            }

            BindSummary();
            BindSeatBookings();
        }


        // ==========================================
        // DISPLAY FORMATTING
        // ==========================================

        public string FormatTime(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "";
            }

            TimeSpan time = (TimeSpan)value;

            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }


        public string GetStatusCss(object value)
        {
            string status = Convert.ToString(value);

            if (status == "Booked")
            {
                return "status-badge status-active";
            }

            if (status == "Completed")
            {
                return "status-badge status-completed";
            }

            if (status == "Cancelled")
            {
                return "status-badge status-cancelled";
            }

            return "status-badge";
        }


        // ==========================================
        // MESSAGE
        // ==========================================

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
