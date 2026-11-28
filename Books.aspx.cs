
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LibTrack
{
    public partial class Books : System.Web.UI.Page
    {
        string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
                BindBooks();
            }
        }

        // Load categories from the Books table
        private void BindCategories()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT Category
                        FROM Books
                        WHERE Category IS NOT NULL
                        AND LTRIM(RTRIM(Category)) <> ''
                        ORDER BY Category";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            ddlCategory.DataSource = reader;
                            ddlCategory.DataTextField = "Category";
                            ddlCategory.DataValueField = "Category";
                            ddlCategory.DataBind();
                        }
                    }
                }

                ddlCategory.Items.Insert(0, new ListItem("All Categories", ""));
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to load book categories.";
            }
        }

        // Load books from the database
        private void BindBooks()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT BookID, Title, Author, Category,
                               ISBN, Publisher, Description, Availability
                        FROM Books
                        WHERE
                        (
                            @Search = ''
                            OR Title LIKE '%' + @Search + '%'
                            OR Author LIKE '%' + @Search + '%'
                            OR CONVERT(NVARCHAR(50), ISBN) LIKE '%' + @Search + '%'
                        )
                        AND
                        (
                            @Category = ''
                            OR Category = @Category
                        )
                        ORDER BY Title";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        string search = txtSearch.Text.Trim();
                        string category = ddlCategory.SelectedValue;

                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;
                        cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = category;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            rptBooks.DataSource = dt;
                            rptBooks.DataBind();

                            lblBookCount.Text = dt.Rows.Count + " books";
                            pnlNoBooks.Visible = dt.Rows.Count == 0;
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to load books. Please check the database.";
            }
        }

        // Search button
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindBooks();
        }

        // Set availability colour
        protected string GetAvailabilityClass(object availability)
        {
            string status = Convert.ToString(availability);

            if (status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            {
                return "availability available";
            }

            return "availability unavailable";
        }
    }
}
