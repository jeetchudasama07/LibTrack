using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace LibTrack
{
    public partial class SeatBooking : System.Web.UI.Page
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
                Session["UserRole"].ToString() != "Student" ||
                Session["StudentID"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                txtBookingDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                ViewState["SelectedSeatID"] = null;

                BindSeats();
            }
        }

        // Refresh seats when date or time slot changes.
        protected void BookingSelectionChanged(object sender, EventArgs e)
        {
            ViewState["SelectedSeatID"] = null;
            lblSelectedSeat.Text = "None";
            lblMessage.Text = "";

            BindSeats();
        }

        // Load seats and calculate availability.
        private void BindSeats()
        {
            DateTime bookingDate;
            TimeSpan startTime;
            TimeSpan endTime;

            if (!GetBookingDetails(out bookingDate, out startTime, out endTime))
            {
                rptSeats.DataSource = null;
                rptSeats.DataBind();
                return;
            }

            int selectedSeatID = -1;

            if (ViewState["SelectedSeatID"] != null)
            {
                selectedSeatID = Convert.ToInt32(ViewState["SelectedSeatID"]);
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        s.SeatID,
                        s.SeatNumber,

                        CASE
                            WHEN s.Status <> 'Available'
                                OR EXISTS
                                (
                                    SELECT 1
                                    FROM dbo.SeatBookings b
                                    WHERE b.SeatID = s.SeatID
                                    AND b.BookingDate = @BookingDate
                                    AND b.Status = 'Booked'
                                    AND b.StartTime < @EndTime
                                    AND b.EndTime > @StartTime
                                )
                            THEN CAST(0 AS BIT)
                            ELSE CAST(1 AS BIT)
                        END AS IsAvailable,

                        CASE
                            WHEN s.SeatID = @SelectedSeatID
                            THEN CAST(1 AS BIT)
                            ELSE CAST(0 AS BIT)
                        END AS IsSelected

                    FROM dbo.Seats s
                    ORDER BY s.SeatNumber";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                    cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime;
                    cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime;
                    cmd.Parameters.Add("@SelectedSeatID", SqlDbType.Int).Value = selectedSeatID;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    rptSeats.DataSource = dt;
                    rptSeats.DataBind();
                }
            }

            // Clear selection if that seat is no longer available.
            if (selectedSeatID != -1)
            {
                bool stillAvailable = false;

                foreach (DataRow row in GetSeatData(bookingDate, startTime, endTime).Rows)
                {
                    if (Convert.ToInt32(row["SeatID"]) == selectedSeatID &&
                        Convert.ToBoolean(row["IsAvailable"]))
                    {
                        stillAvailable = true;
                        break;
                    }
                }

                if (!stillAvailable)
                {
                    ViewState["SelectedSeatID"] = null;
                    lblSelectedSeat.Text = "None";
                }
            }
        }

        // Get the currently selected date and time slot.
        private bool GetBookingDetails(
            out DateTime bookingDate,
            out TimeSpan startTime,
            out TimeSpan endTime)
        {
            bookingDate = DateTime.Today;
            startTime = TimeSpan.Zero;
            endTime = TimeSpan.Zero;

            if (!DateTime.TryParseExact(
                txtBookingDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out bookingDate))
            {
                return false;
            }

            if (bookingDate.Date < DateTime.Today)
            {
                return false;
            }

            string[] times = ddlBookingTime.SelectedValue.Split('|');

            if (times.Length != 2)
            {
                return false;
            }

            if (!TimeSpan.TryParse(times[0], out startTime) ||
                !TimeSpan.TryParse(times[1], out endTime))
            {
                return false;
            }

            return startTime < endTime;
        }

        // Used to verify that a previously selected seat is still available.
        private DataTable GetSeatData(
            DateTime bookingDate,
            TimeSpan startTime,
            TimeSpan endTime)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT
                    s.SeatID,
                    CASE
                        WHEN s.Status <> 'Available'
                            OR EXISTS
                            (
                                SELECT 1
                                FROM dbo.SeatBookings b
                                WHERE b.SeatID = s.SeatID
                                AND b.BookingDate = @BookingDate
                                AND b.Status = 'Booked'
                                AND b.StartTime < @EndTime
                                AND b.EndTime > @StartTime
                            )
                        THEN CAST(0 AS BIT)
                        ELSE CAST(1 AS BIT)
                    END AS IsAvailable
                FROM dbo.Seats s";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime;
                cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // Student selects a seat.
        protected void rptSeats_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectSeat")
            {
                ViewState["SelectedSeatID"] = Convert.ToInt32(e.CommandArgument);

                DateTime bookingDate;
                TimeSpan startTime;
                TimeSpan endTime;

                if (GetBookingDetails(out bookingDate, out startTime, out endTime))
                {
                    lblSelectedSeat.Text = GetSeatNumber(
                        Convert.ToInt32(ViewState["SelectedSeatID"]));

                    lblMessage.Text = "";
                }

                BindSeats();
            }
        }

        private string GetSeatNumber(int seatID)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT SeatNumber FROM dbo.Seats WHERE SeatID = @SeatID", con))
            {
                cmd.Parameters.Add("@SeatID", SqlDbType.Int).Value = seatID;

                con.Open();

                object result = cmd.ExecuteScalar();

                return result == null ? "None" : result.ToString();
            }
        }

        // Save booking.
        protected void btnBookSeat_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (ViewState["SelectedSeatID"] == null)
            {
                ShowMessage("Please select an available seat first.", false);
                return;
            }

            DateTime bookingDate;
            TimeSpan startTime;
            TimeSpan endTime;

            if (!GetBookingDetails(out bookingDate, out startTime, out endTime))
            {
                ShowMessage("Please select a valid booking date and time.", false);
                return;
            }

            int studentID = Convert.ToInt32(Session["StudentID"]);
            int seatID = Convert.ToInt32(ViewState["SelectedSeatID"]);

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Confirm that the seat is still generally available.
                        string seatQuery = @"
                            SELECT COUNT(*)
                            FROM dbo.Seats WITH (UPDLOCK, HOLDLOCK)
                            WHERE SeatID = @SeatID
                            AND Status = 'Available'";

                        using (SqlCommand seatCmd =
                            new SqlCommand(seatQuery, con, transaction))
                        {
                            seatCmd.Parameters.Add("@SeatID", SqlDbType.Int).Value = seatID;

                            int seatExists = Convert.ToInt32(seatCmd.ExecuteScalar());

                            if (seatExists == 0)
                            {
                                transaction.Rollback();
                                ViewState["SelectedSeatID"] = null;
                                lblSelectedSeat.Text = "None";
                                BindSeats();

                                ShowMessage("This seat is currently unavailable.", false);
                                return;
                            }
                        }

                        // Check for overlapping bookings.
                        string conflictQuery = @"
                            SELECT COUNT(*)
                            FROM dbo.SeatBookings WITH (UPDLOCK, HOLDLOCK)
                            WHERE SeatID = @SeatID
                            AND BookingDate = @BookingDate
                            AND Status = 'Booked'
                            AND StartTime < @EndTime
                            AND EndTime > @StartTime";

                        using (SqlCommand conflictCmd =
                            new SqlCommand(conflictQuery, con, transaction))
                        {
                            conflictCmd.Parameters.Add("@SeatID", SqlDbType.Int).Value = seatID;
                            conflictCmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                            conflictCmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime;
                            conflictCmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime;

                            int conflicts = Convert.ToInt32(conflictCmd.ExecuteScalar());

                            if (conflicts > 0)
                            {
                                transaction.Rollback();
                                ViewState["SelectedSeatID"] = null;
                                lblSelectedSeat.Text = "None";
                                BindSeats();

                                ShowMessage("Sorry, this seat has just been booked by another student.", false);
                                return;
                            }
                        }

                        // Insert the booking.
                        string insertQuery = @"
                            INSERT INTO dbo.SeatBookings
                            (StudentID, SeatID, BookingDate, StartTime, EndTime, Status)
                            VALUES
                            (@StudentID, @SeatID, @BookingDate, @StartTime, @EndTime, 'Booked')";

                        using (SqlCommand insertCmd =
                            new SqlCommand(insertQuery, con, transaction))
                        {
                            insertCmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                            insertCmd.Parameters.Add("@SeatID", SqlDbType.Int).Value = seatID;
                            insertCmd.Parameters.Add("@BookingDate", SqlDbType.Date).Value = bookingDate;
                            insertCmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime;
                            insertCmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime;

                            insertCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ViewState["SelectedSeatID"] = null;
                        lblSelectedSeat.Text = "None";

                        BindSeats();

                        ShowMessage("Seat booked successfully!", true);
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        ShowMessage("Unable to complete the booking. Please try again.", false);
                    }
                }
            }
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
