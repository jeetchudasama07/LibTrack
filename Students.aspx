<%@ Page Title="Students" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="Students.aspx.cs"
    Inherits="LibTrack.Students" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Students
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<div class="admin-page">
<div class="container py-4">

    <!-- Header -->
    <div class="d-flex justify-content-between align-items-start mb-4">
        <div>
            <h1 class="page-heading">Students</h1>
            <p class="page-description">Manage registered library students.</p>
        </div>

        <asp:Button ID="btnShowAdd" runat="server"
            Text="+ Add Student"
            CssClass="btn btn-primary"
            OnClick="btnShowAdd_Click" />
    </div>

    <!-- Message -->
    <asp:Label ID="lblMessage" runat="server"
        EnableViewState="false"></asp:Label>

    <!-- Add / Edit Form -->
    <asp:Panel ID="pnlStudentForm" runat="server"
        CssClass="simple-card mb-4" Visible="false">

        <h4>
            <asp:Label ID="lblFormTitle" runat="server"
                Text="Add New Student"></asp:Label>
        </h4>

        <asp:HiddenField ID="hfStudentID" runat="server" />

        <div class="row g-3 mt-1">

            <div class="col-md-6">
                <label class="form-label">Student Name *</label>
                <asp:TextBox ID="txtStudentName" runat="server"
                    CssClass="form-control"
                    MaxLength="100"></asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Email *</label>
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control"
                    TextMode="Email"
                    MaxLength="100"></asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Password *</label>
                <asp:TextBox ID="txtPassword" runat="server"
                    CssClass="form-control"
                    TextMode="Password"
                    MaxLength="100"></asp:TextBox>
                <small class="text-muted">
                    When editing, leave blank to keep the existing password.
                </small>
            </div>

            <div class="col-md-6">
                <label class="form-label">Department</label>
                <asp:TextBox ID="txtDepartment" runat="server"
                    CssClass="form-control"
                    MaxLength="100"></asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Degree</label>
                <asp:TextBox ID="txtDegree" runat="server"
                    CssClass="form-control"
                    MaxLength="100"></asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Semester</label>
                <asp:TextBox ID="txtSemester" runat="server"
                    CssClass="form-control"
                    TextMode="Number"></asp:TextBox>
            </div>

            <div class="col-md-6">
                <label class="form-label">Contact Number</label>
                <asp:TextBox ID="txtContactNo" runat="server"
                    CssClass="form-control"
                    MaxLength="20"></asp:TextBox>
            </div>

        </div>

        <div class="mt-4">
            <asp:Button ID="btnSave" runat="server"
                Text="Save Student"
                CssClass="btn btn-primary"
                OnClick="btnSave_Click" />

            <asp:Button ID="btnCancel" runat="server"
                Text="Cancel"
                CssClass="btn btn-outline-secondary ms-2"
                CausesValidation="false"
                OnClick="btnCancel_Click" />
        </div>

    </asp:Panel>

    <!-- Search -->
    <div class="simple-card mb-4">
        <div class="row g-2">

            <div class="col-md-10">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control"
                    placeholder="Search by student name, ID or email">
                </asp:TextBox>
            </div>

            <div class="col-md-2">
                <asp:Button ID="btnSearch" runat="server"
                    Text="Search"
                    CssClass="btn btn-primary w-100"
                    OnClick="btnSearch_Click" />
            </div>

        </div>
    </div>

    <!-- Student Records -->
    <div class="simple-card">

        <div class="mb-3">
            <h4>All Students</h4>
            <p class="card-description">
                List of students registered in LibTrack.
            </p>
        </div>

        <div class="table-responsive">

            <asp:GridView ID="gvStudents" runat="server"
                AutoGenerateColumns="False"
                CssClass="table align-middle"
                GridLines="None"
                EmptyDataText="No students found."
                OnRowCommand="gvStudents_RowCommand">

                <Columns>

                    <asp:BoundField DataField="StudentID"
                        HeaderText="Student ID" />

                    <asp:BoundField DataField="StudentName"
                        HeaderText="Student Name" />

                    <asp:BoundField DataField="Email"
                        HeaderText="Email" />

                    <asp:BoundField DataField="Department"
                        HeaderText="Department" />

                    <asp:BoundField DataField="Degree"
                        HeaderText="Degree" />

                    <asp:BoundField DataField="Semester"
                        HeaderText="Semester" />

                    <asp:BoundField DataField="ContactNo"
                        HeaderText="Contact" />

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>

                            <asp:LinkButton ID="btnEdit" runat="server"
                                Text="Edit"
                                CssClass="btn btn-sm btn-outline-primary me-1"
                                CommandName="EditStudent"
                                CommandArgument='<%# Eval("StudentID") %>' />

                            <asp:LinkButton ID="btnDelete" runat="server"
                                Text="Delete"
                                CssClass="btn btn-sm btn-outline-danger"
                                CommandName="DeleteStudent"
                                CommandArgument='<%# Eval("StudentID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this student?');" />

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</div>
</div>

</asp:Content>
