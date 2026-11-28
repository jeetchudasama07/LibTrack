using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibTrack
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // If already logged in, redirect to the correct dashboard.
            if (!IsPostBack && Session["UserRole"] != null)
            {
                if (Session["UserRole"].ToString() == "Admin")
                {
                    Response.Redirect("AdminDashboard.aspx");
                }
                else if (Session["UserRole"].ToString() == "Student")
                {
                    Response.Redirect("StudentDashboard.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Please enter your email/Student ID and password.";
                return;
            }

            try
            {
                string connectionString =
                    ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // First check whether the user is an administrator.
                    string adminQuery = @"
                        SELECT AdminID, AdminName
                        FROM Admins
                        WHERE Email = @Email AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(adminQuery, con))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = login;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int adminID = Convert.ToInt32(reader["AdminID"]);
                                string adminName = reader["AdminName"].ToString();

                                reader.Close();

                                Session.Clear();
                                Session["UserRole"] = "Admin";
                                Session["AdminID"] = adminID;
                                Session["AdminName"] = adminName;

                                Response.Redirect("AdminDashboard.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                                return;
                            }
                        }
                    }

                    // If not an administrator, check the student account.
                    int studentID;
                    bool isStudentID = int.TryParse(login, out studentID);

                    string studentQuery = @"
                        SELECT StudentID, StudentName
                        FROM Students
                        WHERE Password = @Password
                        AND
                        (
                            Email = @Login
                            OR (@IsStudentID = 1 AND StudentID = @StudentID)
                        )";

                    using (SqlCommand cmd = new SqlCommand(studentQuery, con))
                    {
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;
                        cmd.Parameters.Add("@Login", SqlDbType.NVarChar, 100).Value = login;
                        cmd.Parameters.Add("@IsStudentID", SqlDbType.Bit).Value = isStudentID;
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value =
                            isStudentID ? (object)studentID : DBNull.Value;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["StudentID"]);
                                string studentName = reader["StudentName"].ToString();

                                reader.Close();

                                Session.Clear();
                                Session["UserRole"] = "Student";
                                Session["StudentID"] = id;
                                Session["StudentName"] = studentName;

                                Response.Redirect("StudentDashboard.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                                return;
                            }
                        }
                    }
                }

                lblMessage.Text = "Invalid email/Student ID or password.";
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to complete login. Please check the database connection.";
            }
        }
    }
}
