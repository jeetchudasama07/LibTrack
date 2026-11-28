using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LibTrack
{
    public partial class BookIssues : System.Web.UI.Page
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

        // Load summary cards and issue records.
        private void BindAll()
        {
            BindSummary();
            BindIssues();
        }

        // Dynamic summary counts.
        private void BindSummary()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        SUM(CASE WHEN Status = 'Requested' THEN 1 ELSE 0 END) AS PendingCount,

                        SUM(CASE WHEN Status = 'Issued'
                                  AND DueDate >= CAST(GETDATE() AS DATE)
                                 THEN 1 ELSE 0 END) AS IssuedCount,

                        SUM(CASE WHEN Status = 'Returned' THEN 1 ELSE 0 END) AS ReturnedCount,

                        SUM(CASE WHEN Status = 'Issued'
                                  AND DueDate < CAST(GETDATE() AS DATE)
                                 THEN 1 ELSE 0 END) AS OverdueCount

                    FROM dbo.BookIssues";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblPending.Text = Convert.ToString(reader["PendingCount"]);
                            lblIssued.Text = Convert.ToString(reader["IssuedCount"]);
                            lblReturned.Text = Convert.ToString(reader["ReturnedCount"]);
                            lblOverdue.Text = Convert.ToString(reader["OverdueCount"]);
                        }
                    }
                }
            }
        }

        // Load issue records with student and book names.
        private void BindIssues()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    WITH IssueData AS
                    (
                        SELECT
                            bi.IssueID,
                            bi.StudentID,
                            bi.BookID,
                            s.StudentName,
                            b.Title,
                            bi.IssueDate,
                            bi.DueDate,
                            bi.ReturnDate,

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
                    )

                    SELECT *
                    FROM IssueData
                    WHERE
                        (
                            @Search = ''
                            OR StudentName LIKE '%' + @Search + '%'
                            OR Title LIKE '%' + @Search + '%'
                        )
                        AND
                        (
                            @Status = 'All'
                            OR DisplayStatus = @Status
                        )
                    ORDER BY
                        CASE WHEN DisplayStatus = 'Requested' THEN 0 ELSE 1 END,
                        IssueID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200)
                        .Value = txtSearch.Text.Trim();

                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30)
                        .Value = ddlStatus.SelectedValue;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        gvBookIssues.DataSource = dt;
                        gvBookIssues.DataBind();
                    }
                }
            }
        }

        // Search and filter.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindAll();
        }

        // Display the correct status style.
        protected string GetStatusCss(object status)
        {
            string value = Convert.ToString(status);

            if (value == "Returned")
                return "status-badge status-returned";

            if (value == "Overdue" || value == "Rejected")
                return "status-badge status-overdue";

            return "status-badge status-active";
        }

        protected bool IsRequested(object status)
        {
            return Convert.ToString(status) == "Requested";
        }

        protected bool CanReturn(object status)
        {
            string value = Convert.ToString(status);
            return value == "Issued" || value == "Overdue";
        }

        // Handle Approve, Reject and Return buttons.
        protected void gvBookIssues_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int issueID;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out issueID))
                return;

            lblMessage.Text = "";

            try
            {
                if (e.CommandName == "Approve")
                {
                    ApproveRequest(issueID);
                }
                else if (e.CommandName == "Reject")
                {
                    RejectRequest(issueID);
                }
                else if (e.CommandName == "Return")
                {
                    ReturnBook(issueID);
                }

                BindAll();
            }
            catch (Exception)
            {
                ShowMessage("An error occurred while updating the book issue.", false);
            }
        }

        // Approve a pending request.
        private void ApproveRequest(int issueID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        int bookID;

                        string checkQuery = @"
                            SELECT BookID
                            FROM dbo.BookIssues WITH (UPDLOCK, ROWLOCK)
                            WHERE IssueID = @IssueID
                            AND Status = 'Requested'";

                        using (SqlCommand cmd = new SqlCommand(checkQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@IssueID", SqlDbType.Int).Value = issueID;

                            object result = cmd.ExecuteScalar();

                            if (result == null)
                            {
                                transaction.Rollback();
                                ShowMessage("This request is no longer pending.", false);
                                return;
                            }

                            bookID = Convert.ToInt32(result);
                        }

                        // Reserve the book only if it is still available.
                        string bookQuery = @"
                            UPDATE dbo.Books
                            SET Availability = 'Unavailable'
                            WHERE BookID = @BookID
                            AND Availability = 'Available'";

                        using (SqlCommand cmd = new SqlCommand(bookQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                transaction.Rollback();
                                ShowMessage("This book is no longer available.", false);
                                return;
                            }
                        }

                        string issueQuery = @"
                            UPDATE dbo.BookIssues
                            SET
                                Status = 'Issued',
                                IssueDate = CAST(GETDATE() AS DATE),
                                DueDate = DATEADD(DAY, 14, CAST(GETDATE() AS DATE))
                            WHERE IssueID = @IssueID
                            AND Status = 'Requested'";

                        using (SqlCommand cmd = new SqlCommand(issueQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@IssueID", SqlDbType.Int).Value = issueID;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new Exception("Request could not be approved.");
                            }
                        }

                        transaction.Commit();
                        ShowMessage("Book request approved and book issued successfully.", true);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Reject a pending request.
        private void RejectRequest(int issueID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.BookIssues
                    SET Status = 'Rejected'
                    WHERE IssueID = @IssueID
                    AND Status = 'Requested'";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@IssueID", SqlDbType.Int).Value = issueID;

                    con.Open();

                    if (cmd.ExecuteNonQuery() == 1)
                        ShowMessage("Book request rejected successfully.", true);
                    else
                        ShowMessage("This request is no longer pending.", false);
                }
            }
        }

        // Mark an issued or overdue book as returned.
        private void ReturnBook(int issueID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        int bookID;

                        string checkQuery = @"
                            SELECT BookID
                            FROM dbo.BookIssues WITH (UPDLOCK, ROWLOCK)
                            WHERE IssueID = @IssueID
                            AND Status = 'Issued'";

                        using (SqlCommand cmd = new SqlCommand(checkQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@IssueID", SqlDbType.Int).Value = issueID;

                            object result = cmd.ExecuteScalar();

                            if (result == null)
                            {
                                transaction.Rollback();
                                ShowMessage("This book is not currently issued.", false);
                                return;
                            }

                            bookID = Convert.ToInt32(result);
                        }

                        string issueQuery = @"
                            UPDATE dbo.BookIssues
                            SET
                                Status = 'Returned',
                                ReturnDate = CAST(GETDATE() AS DATE)
                            WHERE IssueID = @IssueID
                            AND Status = 'Issued'";

                        using (SqlCommand cmd = new SqlCommand(issueQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@IssueID", SqlDbType.Int).Value = issueID;
                            cmd.ExecuteNonQuery();
                        }

                        string bookQuery = @"
                            UPDATE dbo.Books
                            SET Availability = 'Available'
                            WHERE BookID = @BookID";

                        using (SqlCommand cmd = new SqlCommand(bookQuery, con, transaction))
                        {
                            cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ShowMessage("Book marked as returned successfully.", true);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Display operation messages.
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.ForeColor = success
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;
        }
    }
}
