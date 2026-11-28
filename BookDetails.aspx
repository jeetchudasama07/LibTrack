
<%@ Page Title="Book Issues" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="BookIssues.aspx.cs"
    Inherits="LibTrack.BookIssues" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Book Issues
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page">
        <div class="container py-4">

            <!-- Page Header -->
            <div class="mb-4">
                <h1 class="page-heading">Book Issues</h1>
                <p class="page-description">
                    Manage book requests, issues and returns.
                </p>
            </div>

            <!-- Summary Cards -->
            <div class="row g-3 mb-4">

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card issue-summary-card">
                        <p>Pending Requests</p>
                        <h3><asp:Label ID="lblPending" runat="server" Text="0" /></h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card issue-summary-card">
                        <p>Currently Issued</p>
                        <h3><asp:Label ID="lblIssued" runat="server" Text="0" /></h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card issue-summary-card">
                        <p>Returned</p>
                        <h3 class="summary-green">
                            <asp:Label ID="lblReturned" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card issue-summary-card">
                        <p>Overdue</p>
                        <h3 class="summary-red">
                            <asp:Label ID="lblOverdue" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

            </div>

            <!-- Message -->
            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

            <!-- Search and Filter -->
            <div class="simple-card mb-4">
                <div class="row g-2">

                    <div class="col-12 col-md-7">
                        <asp:TextBox
                            ID="txtSearch"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Search by student name or book title">
                        </asp:TextBox>
                    </div>

                    <div class="col-12 col-md-3">
                        <asp:DropDownList
                            ID="ddlStatus"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="All Status" Value="All" />
                            <asp:ListItem Text="Requested" Value="Requested" />
                            <asp:ListItem Text="Issued" Value="Issued" />
                            <asp:ListItem Text="Overdue" Value="Overdue" />
                            <asp:ListItem Text="Returned" Value="Returned" />
                            <asp:ListItem Text="Rejected" Value="Rejected" />

                        </asp:DropDownList>
                    </div>

                    <div class="col-12 col-md-2">
                        <asp:Button
                            ID="btnSearch"
                            runat="server"
                            Text="Search"
                            CssClass="btn btn-primary w-100"
                            OnClick="btnSearch_Click" />
                    </div>

                </div>
            </div>

            <!-- Issue Records -->
            <div class="simple-card">

                <div class="mb-3">
                    <h4>Issue Records</h4>
                    <p class="card-description">
                        Book requests and issue history.
                    </p>
                </div>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvBookIssues"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table align-middle"
                        GridLines="None"
                        DataKeyNames="IssueID"
                        EmptyDataText="No book issue records found."
                        OnRowCommand="gvBookIssues_RowCommand">

                        <Columns>

                            <asp:BoundField
                                DataField="StudentName"
                                HeaderText="Student" />

                            <asp:BoundField
                                DataField="Title"
                                HeaderText="Book" />

                            <asp:BoundField
                                DataField="IssueDate"
                                HeaderText="Issue Date"
                                DataFormatString="{0:dd MMM yyyy}" />

                            <asp:BoundField
                                DataField="DueDate"
                                HeaderText="Due Date"
                                DataFormatString="{0:dd MMM yyyy}" />

                            <asp:BoundField
                                DataField="ReturnDate"
                                HeaderText="Return Date"
                                DataFormatString="{0:dd MMM yyyy}" />

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <span class='<%# GetStatusCss(Eval("DisplayStatus")) %>'>
                                        <%#: Eval("DisplayStatus") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>

                                    <asp:LinkButton
                                        ID="btnApprove"
                                        runat="server"
                                        Text="Approve"
                                        CssClass="btn btn-sm btn-success me-1"
                                        CommandName="Approve"
                                        CommandArgument='<%# Eval("IssueID") %>'
                                        Visible='<%# IsRequested(Eval("DisplayStatus")) %>'
                                        OnClientClick="return confirm('Approve this book request?');" />

                                    <asp:LinkButton
                                        ID="btnReject"
                                        runat="server"
                                        Text="Reject"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CommandName="Reject"
                                        CommandArgument='<%# Eval("IssueID") %>'
                                        Visible='<%# IsRequested(Eval("DisplayStatus")) %>'
                                        OnClientClick="return confirm('Reject this book request?');" />

                                    <asp:LinkButton
                                        ID="btnReturn"
                                        runat="server"
                                        Text="Mark Returned"
                                        CssClass="btn btn-sm btn-outline-primary"
                                        CommandName="Return"
                                        CommandArgument='<%# Eval("IssueID") %>'
                                        Visible='<%# CanReturn(Eval("DisplayStatus")) %>'
                                        OnClientClick="return confirm('Mark this book as returned?');" />

                                    <asp:Label
                                        ID="lblNoAction"
                                        runat="server"
                                        Text="-"
                                        Visible='<%# !IsRequested(Eval("DisplayStatus")) && !CanReturn(Eval("DisplayStatus")) %>' />

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>
    </div>

</asp:Content>
