<%@ Page Title="Admin Dashboard"
    Language="C#"
    MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="LibTrack.AdminDashboard" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Admin Dashboard
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="admin-page">

        <div class="container py-4">

            <!-- Heading -->

            <h2 class="page-heading">
                Admin Dashboard
            </h2>

            <p class="page-description">
                Overview of library activities.
            </p>


            <!-- Statistics -->

            <div class="row g-3 mt-2">

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card">
                        <p>Total Students</p>
                        <h3>
                            <asp:Label ID="lblTotalStudents" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card">
                        <p>Total Books</p>
                        <h3>
                            <asp:Label ID="lblTotalBooks" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card">
                        <p>Books Issued</p>
                        <h3>
                            <asp:Label ID="lblBooksIssued" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-6 col-lg-3">
                    <div class="simple-card">
                        <p>Today's Seats</p>
                        <h3>
                            <asp:Label ID="lblTodaySeats" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

            </div>


            <!-- Lower Section -->

            <div class="row g-3 mt-1">

                <!-- Recent Issues -->

                <div class="col-12 col-lg-8">

                    <div class="simple-card">

                        <h4>Recent Book Issues</h4>

                        <p class="card-description">
                            Recently issued books.
                        </p>

                        <div class="table-responsive">

                            <asp:GridView ID="gvRecentIssues" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table mt-3 align-middle"
                                GridLines="None"
                                EmptyDataText="No book issue records found.">

                                <Columns>

                                    <asp:BoundField
                                        DataField="StudentName"
                                        HeaderText="Student" />

                                    <asp:BoundField
                                        DataField="Title"
                                        HeaderText="Book" />

                                    <asp:BoundField
                                        DataField="IssueDate"
                                        HeaderText="Date"
                                        DataFormatString="{0:dd MMM}" />

                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span class='<%# GetIssueStatusCss(Eval("DisplayStatus")) %>'>
                                                <%#: Eval("DisplayStatus") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>

                </div>


                <!-- Recent Activity -->

                <div class="col-12 col-lg-4">

                    <div class="simple-card">

                        <h4>Recent Activity</h4>

                        <p class="card-description">
                            Latest recorded library activities.
                        </p>

                        <asp:Repeater ID="rptRecentActivity" runat="server">

                            <ItemTemplate>

                                <div class="activity-item">

                                    <%#: Eval("ActivityText") %>

                                    <div class="text-muted small mt-1">
                                        <%# Convert.ToDateTime(Eval("ActivityDate")).ToString("dd MMM yyyy") %>
                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                        <asp:Label ID="lblNoActivity" runat="server"
                            Text="No recent activity available."
                            Visible="false"
                            CssClass="text-muted small">
                        </asp:Label>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
