<%@ Page Title="Profile | LibTrack" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Profile.aspx.cs"
    Inherits="LibTrack.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Profile | LibTrack
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="profile-page">

        <div class="profile-container">

            <!-- Page Header -->

            <div class="profile-header">
                <div>
                    <h1>My Profile</h1>
                    <p>View your account and library information.</p>
                </div>
            </div>


            <!-- Profile Layout -->

            <div class="profile-layout">

                <!-- Personal Information -->

                <div class="profile-card">

                    <div class="profile-card-header">
                        <h2>Personal Information</h2>
                        <p>Your basic student account information.</p>
                    </div>


                    <!-- Profile Avatar -->

                    <div class="profile-user">

                        <div class="profile-avatar">
                            <asp:Label ID="lblAvatar" runat="server" Text="ST" />
                        </div>

                        <div>
                            <h3>
                                <asp:Label ID="lblProfileName" runat="server" />
                            </h3>

                            <span>Student</span>
                        </div>

                    </div>


                    <!-- Information -->

                    <div class="profile-information">

                        <div class="profile-information-item">
                            <span class="profile-label">Full Name</span>
                            <span class="profile-value">
                                <asp:Label ID="lblFullName" runat="server" />
                            </span>
                        </div>

                        <div class="profile-information-item">
                            <span class="profile-label">Student ID</span>
                            <span class="profile-value">
                                <asp:Label ID="lblStudentID" runat="server" />
                            </span>
                        </div>

                        <div class="profile-information-item">
                            <span class="profile-label">Email</span>
                            <span class="profile-value">
                                <asp:Label ID="lblEmail" runat="server" />
                            </span>
                        </div>

                        <div class="profile-information-item">
                            <span class="profile-label">Department</span>
                            <span class="profile-value">
                                <asp:Label ID="lblDepartment" runat="server" />
                            </span>
                        </div>

                    </div>

                </div>


                <!-- Library Activity -->

                <div class="profile-card">

                    <div class="profile-card-header">
                        <h2>Library Activity</h2>
                        <p>Your current library activity.</p>
                    </div>


                    <!-- Profile Statistics -->

                    <div class="profile-stats">

                        <div class="profile-stat">
                            <span class="profile-stat-number">
                                <asp:Label ID="lblBooksIssued" runat="server" Text="0" />
                            </span>

                            <span class="profile-stat-label">
                                Books Issued
                            </span>
                        </div>

                        <div class="profile-stat">
                            <span class="profile-stat-number">
                                <asp:Label ID="lblActiveBookings" runat="server" Text="0" />
                            </span>

                            <span class="profile-stat-label">
                                Active Booking
                            </span>
                        </div>

                        <div class="profile-stat">
                            <span class="profile-stat-number">
                                <asp:Label ID="lblBooksRead" runat="server" Text="0" />
                            </span>

                            <span class="profile-stat-label">
                                Books Read
                            </span>
                        </div>

                    </div>


                    <!-- Current Book -->

                    <div class="profile-section">

                        <h3>Currently Issued</h3>

                        <asp:Panel ID="pnlCurrentBook" runat="server">

                            <div class="profile-book">

                                <div class="profile-book-icon">
                                    📚
                                </div>

                                <div class="profile-book-info">

                                    <strong>
                                        <asp:Label ID="lblCurrentBook" runat="server" />
                                    </strong>

                                    <span>
                                        Due:
                                        <asp:Label ID="lblBookDueDate" runat="server" />
                                    </span>

                                </div>

                            </div>

                        </asp:Panel>

                        <asp:Label ID="lblNoCurrentBook" runat="server"
                            Text="You currently have no issued books."
                            Visible="false">
                        </asp:Label>

                    </div>


                    <!-- Current Seat -->

                    <div class="profile-section">

                        <h3>Current Seat Booking</h3>

                        <asp:Panel ID="pnlCurrentSeat" runat="server">

                            <div class="profile-booking">

                                <div>
                                    <strong>
                                        <asp:Label ID="lblCurrentSeat" runat="server" />
                                    </strong>

                                    <span>
                                        <asp:Label ID="lblSeatDate" runat="server" />
                                    </span>
                                </div>

                                <span class="profile-status">
                                    Active
                                </span>

                            </div>

                        </asp:Panel>

                        <asp:Label ID="lblNoCurrentSeat" runat="server"
                            Text="You have no active seat bookings."
                            Visible="false">
                        </asp:Label>

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>