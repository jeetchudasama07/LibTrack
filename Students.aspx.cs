using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace LibTrack
{
    public partial class Students : System.Web.UI.Page
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["LibTrackDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents("");
            }
        }

        // READ: Load all students or search results
        private void LoadStudents(string searchText)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT StudentID, StudentName, Email,
                           Department, Degree, Semester, ContactNo
                    FROM Students
                    WHERE
                        StudentName LIKE @Search
                        OR Email LIKE @Search
                        OR CAST(StudentID AS NVARCHAR(20)) LIKE @Search
                    ORDER BY StudentID DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 120)
                        .Value = "%" + searchText + "%";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        gvStudents.DataSource = dt;
                        gvStudents.DataBind();
                    }
                }
            }
        }

        // CREATE: Show blank form
        protected void btnShowAdd_Click(object sender, EventArgs e)
        {
            ClearForm();

            lblFormTitle.Text = "Add New Student";
            btnSave.Text = "Save Student";
            pnlStudentForm.Visible = true;
        }

        // CREATE / UPDATE: Save student
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtStudentName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string department = txtDepartment.Text.Trim();
            string degree = txtDegree.Text.Trim();
            string contact = txtContactNo.Text.Trim();

            int semester;
            object semesterValue = DBNull.Value;

            if (!string.IsNullOrWhiteSpace(txtSemester.Text))
            {
                if (!int.TryParse(txtSemester.Text, out semester))
                {
                    ShowMessage("Enter a valid semester number.");
                    return;
                }

                semesterValue = semester;
            }

            if (name == "" || email == "")
            {
                ShowMessage("Student name and email are required.");
                return;
            }

            bool isUpdate = !string.IsNullOrEmpty(hfStudentID.Value);

            if (!isUpdate && string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Password is required for a new student.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query;

                    if (isUpdate)
                    {
                        query = @"
                            UPDATE Students
                            SET StudentName = @Name,
                                Email = @Email,
                                Password = CASE
                                    WHEN @Password = '' THEN Password
                                    ELSE @Password
                                END,
                                Department = @Department,
                                Degree = @Degree,
                                Semester = @Semester,
                                ContactNo = @Contact
                            WHERE StudentID = @StudentID";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO Students
                            (StudentName, Email, Password, Department,
                             Degree, Semester, ContactNo)
                            VALUES
                            (@Name, @Email, @Password, @Department,
                             @Degree, @Semester, @Contact)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = password;
                        cmd.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value =
                            department == "" ? (object)DBNull.Value : department;
                        cmd.Parameters.Add("@Degree", SqlDbType.NVarChar, 100).Value =
                            degree == "" ? (object)DBNull.Value : degree;
                        cmd.Parameters.Add("@Semester", SqlDbType.Int).Value = semesterValue;
                        cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 20).Value =
                            contact == "" ? (object)DBNull.Value : contact;

                        if (isUpdate)
                        {
                            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value =
                                Convert.ToInt32(hfStudentID.Value);
                        }

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage(isUpdate
                                ? "Student details updated successfully."
                                : "Student added successfully.");

                            pnlStudentForm.Visible = false;
                            ClearForm();
                            LoadStudents(txtSearch.Text.Trim());
                        }
                        else
                        {
                            ShowMessage("No student record was changed.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to save student: " + ex.Message);
            }
        }

        // UPDATE: Load selected student's details into the form
        private void EditStudent(int studentID)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT StudentID, StudentName, Email,
                           Department, Degree, Semester, ContactNo
                    FROM Students
                    WHERE StudentID = @StudentID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfStudentID.Value = reader["StudentID"].ToString();
                            txtStudentName.Text = reader["StudentName"].ToString();
                            txtEmail.Text = reader["Email"].ToString();

                            // Never retrieve or display the stored password.
                            txtPassword.Text = "";

                            txtDepartment.Text = reader["Department"] == DBNull.Value
                                ? "" : reader["Department"].ToString();

                            txtDegree.Text = reader["Degree"] == DBNull.Value
                                ? "" : reader["Degree"].ToString();

                            txtSemester.Text = reader["Semester"] == DBNull.Value
                                ? "" : reader["Semester"].ToString();

                            txtContactNo.Text = reader["ContactNo"] == DBNull.Value
                                ? "" : reader["ContactNo"].ToString();

                            lblFormTitle.Text = "Update Student Details";
                            btnSave.Text = "Update Student";
                            pnlStudentForm.Visible = true;
                        }
                    }
                }
            }
        }

        // DELETE: Remove selected student
        private void DeleteStudent(int studentID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Students WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("Student deleted successfully.");
                        }
                        else
                        {
                            ShowMessage("Student record was not found.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This student has related library records. " +
                        "Deletion is blocked to preserve borrowing and booking history.");
                }
                else
                {
                    ShowMessage("Unable to delete student: " + ex.Message);
                }
            }

            LoadStudents(txtSearch.Text.Trim());
        }

        // Handle Edit and Delete buttons
        protected void gvStudents_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int studentID;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out studentID))
                return;

            if (e.CommandName == "EditStudent")
            {
                EditStudent(studentID);
            }
            else if (e.CommandName == "DeleteStudent")
            {
                DeleteStudent(studentID);
            }
        }

        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text.Trim());
        }

        // CANCEL FORM
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            pnlStudentForm.Visible = false;
        }

        private void ClearForm()
        {
            hfStudentID.Value = "";
            txtStudentName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtDepartment.Text = "";
            txtDegree.Text = "";
            txtSemester.Text = "";
            txtContactNo.Text = "";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }
    }
}
