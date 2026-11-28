
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace LibTrack
{
    public partial class BookDetails : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBookDetails();
            }
        }

        private void LoadBookDetails()
        {
            int bookID;

            if (!int.TryParse(Request.QueryString["BookID"], out bookID))
            {
                lblMessage.Text = "Invalid book selection.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT BookID, Title, Author, Category,
                               ISBN, Publisher, Description, Availability
                        FROM Books
                        WHERE BookID = @BookID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string title = reader["Title"].ToString();
                                string author = reader["Author"].ToString();
                                string category = reader["Category"].ToString();
                                string availability = reader["Availability"].ToString();

                                lblCoverTitle.Text = HttpUtility.HtmlEncode(title.ToUpper());
                                lblCoverAuthor.Text = HttpUtility.HtmlEncode(author);

                                lblTitle.Text = HttpUtility.HtmlEncode(title);
                                lblAuthor.Text = HttpUtility.HtmlEncode(author);

                                lblCategory.Text = HttpUtility.HtmlEncode(category);
                                lblCategoryInfo.Text = HttpUtility.HtmlEncode(category);

                                lblISBN.Text = HttpUtility.HtmlEncode(reader["ISBN"].ToString());
                                lblPublisher.Text = HttpUtility.HtmlEncode(reader["Publisher"].ToString());

                                lblDescription.Text =
                                    HttpUtility.HtmlEncode(reader["Description"].ToString());

                                lblAvailability.Text = HttpUtility.HtmlEncode(availability);

                                if (availability.Equals("Available",
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    lblAvailability.CssClass =
                                        "details-info-value available-text";

                                    lblStatusMessage.Text =
                                        "This book is currently available for request.";

                                    btnRequestBook.Enabled = true;
                                }
                                else
                                {
                                    lblAvailability.CssClass = "details-info-value";

                                    lblStatusMessage.Text =
                                        "This book is currently unavailable.";

                                    btnRequestBook.Enabled = false;
                                }

                                pnlBookDetails.Visible = true;
                            }
                            else
                            {
                                lblMessage.Text = "The selected book could not be found.";
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to load book details. Please try again.";
            }
        }

        protected void btnRequestBook_Click(object sender, EventArgs e)
        {
            // A student must be logged in to request a book.
            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Student" ||
                Session["StudentID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int bookID;
            if (!int.TryParse(Request.QueryString["BookID"], out bookID))
            {
                lblMessage.Text = "Invalid book selection.";
                return;
            }

            int studentID = Convert.ToInt32(Session["StudentID"]);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check whether the book is available.
                    string availabilityQuery = @"
                        SELECT Availability
                        FROM Books
                        WHERE BookID = @BookID";

                    string availability;

                    using (SqlCommand cmd = new SqlCommand(availabilityQuery, con))
                    {
                        cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            lblMessage.Text = "Book not found.";
                            return;
                        }

                        availability = result.ToString();
                    }

                    if (!availability.Equals("Available",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        lblMessage.Text = "This book is currently unavailable.";
                        btnRequestBook.Enabled = false;
                        return;
                    }

                    // Prevent duplicate pending requests or active issues.
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM BookIssues
                        WHERE StudentID = @StudentID
                        AND BookID = @BookID
                        AND Status IN ('Requested', 'Issued')";

                    using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                    {
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                        cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                        int existingRequest = Convert.ToInt32(cmd.ExecuteScalar());

                        if (existingRequest > 0)
                        {
                            lblMessage.ForeColor =
                                System.Drawing.Color.DarkOrange;

                            lblMessage.Text =
                                "You already have a pending request or active issue for this book.";

                            btnRequestBook.Enabled = false;
                            return;
                        }
                    }

                    // Insert the new book request.
                    string insertQuery = @"
                        INSERT INTO BookIssues
                        (StudentID, BookID, Status)
                        VALUES
                        (@StudentID, @BookID, 'Requested')";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                        cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                        cmd.ExecuteNonQuery();
                    }

                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text =
                        "Your book request has been submitted successfully!";

                    btnRequestBook.Text = "Request Submitted";
                    btnRequestBook.Enabled = false;

                    lblStatusMessage.Text =
                        "Your request is waiting for administrator approval.";
                }
            }
            catch (Exception)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text =
                    "Unable to submit your request. Please try again.";
            }
        }
    }
}
