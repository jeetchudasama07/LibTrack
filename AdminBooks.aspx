<%@ Page Title="Books" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminBooks.aspx.cs"
    Inherits="LibTrack.AdminBooks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Books
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page">
        <div class="container py-4">

            <!-- Page Header -->
            <div class="d-flex justify-content-between align-items-start mb-4">

                <div>
                    <h1 class="page-heading">Books</h1>
                    <p class="page-description">
                        Manage books available in the library.
                    </p>
                </div>

                <asp:Button
                    ID="btnAddBook"
                    runat="server"
                    Text="+ Add Book"
                    CssClass="btn btn-primary"
                    CausesValidation="false"
                    OnClick="btnAddBook_Click" />

            </div>

            <!-- Message -->
            <asp:Label
                ID="lblMessage"
                runat="server"
                EnableViewState="false" />

            <!-- Add / Edit Form -->
            <asp:Panel
                ID="pnlBookForm"
                runat="server"
                CssClass="simple-card mb-4"
                Visible="false">

                <h4 class="mb-3">
                    <asp:Label ID="lblFormHeading" runat="server" Text="Add New Book" />
                </h4>

                <asp:HiddenField ID="hfBookID" runat="server" />

                <div class="row g-3">

                    <div class="col-12 col-md-6">
                        <label class="form-label">Book Title</label>
                        <asp:TextBox ID="txtTitle" runat="server"
                            CssClass="form-control" MaxLength="200" />
                    </div>

                    <div class="col-12 col-md-6">
                        <label class="form-label">Author</label>
                        <asp:TextBox ID="txtAuthor" runat="server"
                            CssClass="form-control" MaxLength="150" />
                    </div>

                    <div class="col-12 col-md-6">
                        <label class="form-label">Category</label>
                        <asp:TextBox ID="txtCategory" runat="server"
                            CssClass="form-control" MaxLength="100" />
                    </div>

                    <div class="col-12 col-md-6">
                        <label class="form-label">ISBN</label>
                        <asp:TextBox ID="txtISBN" runat="server"
                            CssClass="form-control" MaxLength="30" />
                    </div>

                    <div class="col-12 col-md-6">
                        <label class="form-label">Publisher</label>
                        <asp:TextBox ID="txtPublisher" runat="server"
                            CssClass="form-control" MaxLength="150" />
                    </div>

                    <div class="col-12 col-md-6">
                        <label class="form-label">Availability</label>
                        <asp:DropDownList ID="ddlAvailability" runat="server"
                            CssClass="form-select">
                            <asp:ListItem Text="Available" Value="Available" />
                            <asp:ListItem Text="Unavailable" Value="Unavailable" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-12">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine" Rows="3" />
                    </div>

                </div>

                <div class="d-flex gap-2 mt-3">

                    <asp:Button ID="btnSaveBook" runat="server"
                        Text="Save Book"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveBook_Click" />

                    <asp:Button ID="btnCancel" runat="server"
                        Text="Cancel"
                        CssClass="btn btn-outline-secondary"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />

                </div>

            </asp:Panel>

            <!-- Search and Filter -->
            <div class="simple-card mb-4">

                <div class="row g-2">

                    <div class="col-12 col-md-8">
                        <asp:TextBox ID="txtSearch" runat="server"
                            CssClass="form-control"
                            placeholder="Search by book title or author" />
                    </div>

                    <div class="col-12 col-md-2">
                        <asp:DropDownList ID="ddlCategory" runat="server"
                            CssClass="form-select">
                            <asp:ListItem Text="All Categories" Value="" />
                            <asp:ListItem Text="Computer Science" Value="Computer Science" />
                            <asp:ListItem Text="Programming" Value="Programming" />
                            <asp:ListItem Text="Database" Value="Database" />
                            <asp:ListItem Text="Networking" Value="Networking" />
                            <asp:ListItem Text="Literature" Value="Literature" />
                            <asp:ListItem Text="Fiction" Value="Fiction" />
                            <asp:ListItem Text="Engineering" Value="Engineering" />
                            <asp:ListItem Text="Science" Value="Science" />
                        </asp:DropDownList>
                    </div>

                    <div class="col-12 col-md-2">
                        <asp:Button ID="btnSearch" runat="server"
                            Text="Search"
                            CssClass="btn btn-primary w-100"
                            CausesValidation="false"
                            OnClick="btnSearch_Click" />
                    </div>

                </div>

            </div>

            <!-- Books Table -->
            <div class="simple-card">

                <div class="mb-3">
                    <h4>Library Books</h4>
                    <p class="card-description">
                        Books currently stored in the library database.
                    </p>
                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvBooks"
                        runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="BookID"
                        CssClass="table align-middle"
                        GridLines="None"
                        EmptyDataText="No books found."
                        OnRowCommand="gvBooks_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="BookID"
                                HeaderText="Book ID" />

                            <asp:BoundField DataField="Title"
                                HeaderText="Book Title" />

                            <asp:BoundField DataField="Author"
                                HeaderText="Author" />

                            <asp:BoundField DataField="Category"
                                HeaderText="Category" />

                            <asp:BoundField DataField="ISBN"
                                HeaderText="ISBN" />

                            <asp:BoundField DataField="Publisher"
                                HeaderText="Publisher" />

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("Availability")) == "Available" ? "status-badge status-active" : "status-badge status-inactive" %>'>
                                        <%#: Eval("Availability") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>

                                    <asp:Button
                                        ID="btnEdit"
                                        runat="server"
                                        Text="Edit"
                                        CssClass="btn btn-sm btn-outline-primary me-1"
                                        CommandName="EditBook"
                                        CommandArgument='<%# Eval("BookID") %>'
                                        CausesValidation="false" />

                                    <asp:Button
                                        ID="btnDelete"
                                        runat="server"
                                        Text="Delete"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CommandName="DeleteBook"
                                        CommandArgument='<%# Eval("BookID") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this book?');" />

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>
    </div>

</asp:Content>
