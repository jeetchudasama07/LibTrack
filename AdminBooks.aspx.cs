using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LibTrack
{
    public partial class AdminBooks : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBooks();
            }
        }

        // Display books and apply search/category filters.
        private void BindBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT BookID, Title, Author, Category,
                           ISBN, Publisher, Description, Availability
                    FROM dbo.Books
                    WHERE
                        (@Search = ''
                         OR Title LIKE @SearchPattern
                         OR Author LIKE @SearchPattern)
                        AND
                        (@Category = '' OR Category = @Category)
                    ORDER BY BookID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    string search = txtSearch.Text.Trim();

                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200)
                        .Value = search;

                    cmd.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 202)
                        .Value = "%" + search + "%";

                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100)
                        .Value = ddlCategory.SelectedValue;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        gvBooks.DataSource = dt;
                        gvBooks.DataBind();
                    }
                }
            }
        }

        // Open the form for adding a new book.
        protected void btnAddBook_Click(object sender, EventArgs e)
        {
            ClearForm();

            lblFormHeading.Text = "Add New Book";
            btnSaveBook.Text = "Save Book";

            pnlBookForm.Visible = true;
            lblMessage.Text = "";
        }

        // Save a new book or update an existing book.
        protected void btnSaveBook_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = txtCategory.Text.Trim();
            string isbn = txtISBN.Text.Trim();
            string publisher = txtPublisher.Text.Trim();
            string description = txtDescription.Text.Trim();
            string availability = ddlAvailability.SelectedValue;

            if (title == "" || author == "" || category == "")
            {
                ShowMessage(
                    "Please enter the book title, author and category.",
                    false);

                pnlBookForm.Visible = true;
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query;

                if (string.IsNullOrEmpty(hfBookID.Value))
                {
                    query = @"
                        INSERT INTO dbo.Books
                            (Title, Author, Category, ISBN,
                             Publisher, Description, Availability)
                        VALUES
                            (@Title, @Author, @Category, @ISBN,
                             @Publisher, @Description, @Availability)";
                }
                else
                {
                    query = @"
                        UPDATE dbo.Books
                        SET Title = @Title,
                            Author = @Author,
                            Category = @Category,
                            ISBN = @ISBN,
                            Publisher = @Publisher,
                            Description = @Description,
                            Availability = @Availability
                        WHERE BookID = @BookID";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200)
                        .Value = title;

                    cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 150)
                        .Value = author;

                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100)
                        .Value = category;

                    cmd.Parameters.Add("@ISBN", SqlDbType.NVarChar, 30)
                        .Value = isbn == "" ? (object)DBNull.Value : isbn;

                    cmd.Parameters.Add("@Publisher", SqlDbType.NVarChar, 150)
                        .Value = publisher == "" ? (object)DBNull.Value : publisher;

                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1)
                        .Value = description == "" ? (object)DBNull.Value : description;

                    cmd.Parameters.Add("@Availability", SqlDbType.NVarChar, 30)
                        .Value = availability;

                    if (!string.IsNullOrEmpty(hfBookID.Value))
                    {
                        cmd.Parameters.Add("@BookID", SqlDbType.Int)
                            .Value = Convert.ToInt32(hfBookID.Value);
                    }

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        pnlBookForm.Visible = false;
                        ClearForm();

                        ShowMessage(
                            string.IsNullOrEmpty(hfBookID.Value)
                                ? "Book added successfully."
                                : "Book updated successfully.",
                            true);

                        BindBooks();
                    }
                    else
                    {
                        ShowMessage("No book record was changed.", false);
                    }
                }
            }
        }

        // Edit or delete a selected book.
        protected void gvBooks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditBook")
            {
                int bookID = Convert.ToInt32(e.CommandArgument);
                LoadBookForEditing(bookID);
            }
            else if (e.CommandName == "DeleteBook")
            {
                int bookID = Convert.ToInt32(e.CommandArgument);
                DeleteBook(bookID);
            }
        }

        // Load selected book details into the form.
        private void LoadBookForEditing(int bookID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT Title, Author, Category, ISBN,
                           Publisher, Description, Availability
                    FROM dbo.Books
                    WHERE BookID = @BookID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfBookID.Value = bookID.ToString();

                            txtTitle.Text = Convert.ToString(reader["Title"]);
                            txtAuthor.Text = Convert.ToString(reader["Author"]);
                            txtCategory.Text = Convert.ToString(reader["Category"]);
                            txtISBN.Text = reader["ISBN"] == DBNull.Value
                                ? "" : Convert.ToString(reader["ISBN"]);

                            txtPublisher.Text = reader["Publisher"] == DBNull.Value
                                ? "" : Convert.ToString(reader["Publisher"]);

                            txtDescription.Text = reader["Description"] == DBNull.Value
                                ? "" : Convert.ToString(reader["Description"]);

                            string availability =
                                Convert.ToString(reader["Availability"]);

                            ddlAvailability.SelectedValue =
                                availability == "Unavailable"
                                    ? "Unavailable" : "Available";

                            lblFormHeading.Text = "Edit Book";
                            btnSaveBook.Text = "Update Book";

                            pnlBookForm.Visible = true;
                            lblMessage.Text = "";
                        }
                    }
                }
            }
        }

        // Delete selected book.
        private void DeleteBook(int bookID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query =
                        "DELETE FROM dbo.Books WHERE BookID = @BookID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@BookID", SqlDbType.Int)
                            .Value = bookID;

                        con.Open();

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Book deleted successfully.", true);
                        }
                        else
                        {
                            ShowMessage("Book record was not found.", false);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This book cannot be deleted because it is linked to a book issue record.",
                        false);
                }
                else
                {
                    ShowMessage(
                        "Unable to delete the book. Please check the database.",
                        false);
                }
            }

            BindBooks();
        }

        // Search books.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindBooks();
        }

        // Close the form.
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            pnlBookForm.Visible = false;
            lblMessage.Text = "";
        }

        // Clear form fields.
        private void ClearForm()
        {
            hfBookID.Value = "";

            txtTitle.Text = "";
            txtAuthor.Text = "";
            txtCategory.Text = "";
            txtISBN.Text = "";
            txtPublisher.Text = "";
            txtDescription.Text = "";

            ddlAvailability.SelectedValue = "Available";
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
