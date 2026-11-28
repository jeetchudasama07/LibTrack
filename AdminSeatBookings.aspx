<%@ Page Title="Seat Bookings" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminSeatBookings.aspx.cs"
    Inherits="LibTrack.AdminSeatBookings" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Seat Bookings
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="admin-page">

        <div class="container py-4">

            <!-- Page Header -->

            <div class="mb-4">
                <h1 class="page-heading">Seat Bookings</h1>
                <p class="page-description">
                    Manage and monitor library seat reservations.
                </p>
            </div>


            <!-- Summary Cards -->

            <div class="row g-3 mb-4">

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Total Seats</p>
                        <h3>
                            <asp:Label ID="lblTotalSeats" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Booked Seats</p>
                        <h3>
                            <asp:Label ID="lblBookedSeats" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Available Seats</p>
                        <h3 class="summary-green">
                            <asp:Label ID="lblAvailableSeats" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

            </div>


            <!-- Search and Filter -->

            <div class="simple-card mb-4">

                <div class="row g-2">

                    <div class="col-12 col-md-7">

                        <asp:TextBox ID="txtSearch" runat="server"
                            CssClass="form-control"
                            placeholder="Search by student name or seat number">
                        </asp:TextBox>

                    </div>

                    <div class="col-12 col-md-3">

                        <asp:DropDownList ID="ddlStatusFilter" runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="All Status" Value="All" />
                            <asp:ListItem Text="Booked" Value="Booked" />
                            <asp:ListItem Text="Completed" Value="Completed" />
                            <asp:ListItem Text="Cancelled" Value="Cancelled" />

                        </asp:DropDownList>

                    </div>

                    <div class="col-12 col-md-2">

                        <asp:Button ID="btnSearch" runat="server"
                            Text="Search"
                            CssClass="btn btn-primary w-100"
                            OnClick="btnSearch_Click" />

                    </div>

                </div>

            </div>


            <!-- Booking Records -->

            <div class="simple-card">

                <div class="mb-3">

                    <h4>Booking Records</h4>

                    <p class="card-description">
                        Recent library seat booking records.
                    </p>

                </div>

                <div class="table-responsive">

                    <asp:GridView ID="gvSeatBookings" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="BookingID"
                        CssClass="table align-middle"
                        GridLines="None"
                        EmptyDataText="No seat bookings found."
                        OnRowCommand="gvSeatBookings_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="StudentName"
                                HeaderText="Student" />

                            <asp:BoundField DataField="StudentID"
                                HeaderText="Student ID" />

                            <asp:BoundField DataField="SeatNumber"
                                HeaderText="Seat" />

                            <asp:BoundField DataField="BookingDate"
                                HeaderText="Date"
                                DataFormatString="{0:dd MMM yyyy}" />

                            <asp:TemplateField HeaderText="Time">

                                <ItemTemplate>
                                    <%# FormatTime(Eval("StartTime")) %>
                                    -
                                    <%# FormatTime(Eval("EndTime")) %>
                                </ItemTemplate>

                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Status">

                                <ItemTemplate>

                                    <asp:Label ID="lblStatus" runat="server"
                                        Text='<%# Eval("Status") %>'
                                        CssClass='<%# GetStatusCss(Eval("Status")) %>'>
                                    </asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Action">

                                <ItemTemplate>

                                    <div class="d-flex gap-2 flex-wrap">

                                        <asp:LinkButton ID="btnComplete" runat="server"
                                            Text="Complete"
                                            CommandName="CompleteBooking"
                                            CommandArgument='<%# Eval("BookingID") %>'
                                            CssClass="btn btn-sm btn-outline-primary"
                                            Visible='<%# Convert.ToString(Eval("Status")) == "Booked" %>'
                                            CausesValidation="false">
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnCancel" runat="server"
                                            Text="Cancel"
                                            CommandName="CancelBooking"
                                            CommandArgument='<%# Eval("BookingID") %>'
                                            CssClass="btn btn-sm btn-outline-danger"
                                            Visible='<%# Convert.ToString(Eval("Status")) == "Booked" %>'
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Are you sure you want to cancel this booking?');">
                                        </asp:LinkButton>

                                    </div>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

                <asp:Label ID="lblMessage" runat="server"
                    EnableViewState="false">
                </asp:Label>

            </div>

        </div>

    </div>

</asp:Content>
