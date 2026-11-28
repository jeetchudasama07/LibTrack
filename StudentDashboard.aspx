<%@ Page Title="Dashboard | LibTrack" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="StudentDashboard.aspx.cs"
    Inherits="LibTrack.StudentDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Dashboard | LibTrack
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="dashboard-page">

        <div class="dashboard-container">

            <!-- Welcome Section -->

            <section class="welcome-section">

                <div>
                    <h1>
                        <asp:Label ID="lblWelcome" runat="server" Text="Welcome" />
                    </h1>

                    <p>
                        Here's what's happening with your library account.
                    </p>
                </div>

            </section>


            <!-- Summary Cards -->

            <section class="summary-cards">

                <!-- Books Issued -->

                <div class="summary-card">

                    <div class="summary-card-content">

                        <span class="summary-label">
                            Books Issued
                        </span>

                        <span class="summary-number">
                            <asp:Label ID="lblBooksIssued" runat="server" Text="0" />
                        </span>

                    </div>

                    <div class="summary-icon books-icon">
                        📚
                    </div>

                </div>


                <!-- Seat Booking -->

                <div class="summary-card">

                    <div class="summary-card-content">

                        <span class="summary-label">
                            Seat Booking
                        </span>

                        <span class="summary-number">
                            <asp:Label ID="lblSeatBookings" runat="server" Text="0" />
                        </span>

                    </div>

                    <div class="summary-icon seat-icon">
                        🪑
                    </div>

                </div>


                <!-- Notifications -->

                <div class="summary-card">

                    <div class="summary-card-content">

                        <span class="summary-label">
                            Notifications
                        </span>

                        <span class="summary-number">
                            <asp:Label ID="lblNotifications" runat="server" Text="0" />
                        </span>

                    </div>

                    <div class="summary-icon notification-icon">
                        🔔
                    </div>

                </div>

            </section>


            <!-- Main Dashboard Grid -->

            <section class="dashboard-grid">


                <!-- My Books -->

                <div class="dashboard-section books-section">

                    <div class="section-header">

                        <div>
                            <h2>My Books</h2>

                            <p>
                                Books currently issued to you
                            </p>
                        </div>

                        <a href="Books.aspx" class="section-link">
                            View all
                        </a>

                    </div>


                    <div class="table-wrapper">

                        <table class="books-table">

                            <thead>
                                <tr>
                                    <th>Book</th>
                                    <th>Issue Date</th>
                                    <th>Due Date</th>
                                    <th>Status</th>
                                </tr>
                            </thead>

                            <tbody>

                                <asp:Repeater ID="rptMyBooks" runat="server">

                                    <ItemTemplate>

                                        <tr>

                                            <td>
                                                <div class="book-name">
                                                    <%#: Eval("Title") %>
                                                </div>

                                                <div class="book-author">
                                                    <%#: Eval("Author") %>
                                                </div>
                                            </td>

                                            <td>
                                                <%# Convert.ToDateTime(Eval("IssueDate")).ToString("dd MMM yyyy") %>
                                            </td>

                                            <td>
                                                <%# Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") %>
                                            </td>

                                            <td>
                                                <span class='<%# GetBookStatusCss(Eval("DisplayStatus")) %>'>
                                                    <%#: Eval("DisplayStatus") %>
                                                </span>
                                            </td>

                                        </tr>

                                    </ItemTemplate>

                                </asp:Repeater>

                            </tbody>

                        </table>

                        <asp:Label ID="lblNoBooks" runat="server"
                            Text="You currently have no issued books."
                            Visible="false">
                        </asp:Label>

                    </div>

                </div>


                <!-- Recent Notifications -->

                <div class="dashboard-section notifications-section">

                    <div class="section-header">

                        <div>
                            <h2>Recent Notifications</h2>

                            <p>
                                Your latest library updates
                            </p>
                        </div>

                        <a href="Notifications.aspx" class="section-link">
                            View all
                        </a>

                    </div>


                    <div class="notification-list">

                        <asp:Repeater ID="rptNotifications" runat="server">

                            <ItemTemplate>

                                <div class="notification-item">

                                    <div class="notification-dot">
                                    </div>

                                    <div class="notification-content">

                                        <h3>
                                            <%#: Eval("Title") %>
                                        </h3>

                                        <p>
                                            <%#: Eval("Message") %>
                                        </p>

                                        <span class="notification-time">
                                            <%# Convert.ToDateTime(Eval("NotificationDate")).ToString("dd MMM yyyy, hh:mm tt") %>
                                        </span>

                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                        <asp:Label ID="lblNoNotifications" runat="server"
                            Text="No notifications available."
                            Visible="false">
                        </asp:Label>

                    </div>

                </div>

            </section>

        </div>

    </div>

</asp:Content>
