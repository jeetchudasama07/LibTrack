<%@ Page Title="Seat Booking | LibTrack" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="SeatBooking.aspx.cs"
    Inherits="LibTrack.SeatBooking" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Seat Booking | LibTrack
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="seat-booking-page">
        <div class="seat-booking-container">

            <div class="page-header">
                <div>
                    <h1>Seat Booking</h1>
                    <p>Reserve a seat in the library for your study session.</p>
                </div>
            </div>

            <div class="booking-controls">

                <div class="booking-field">
                    <label for="<%= txtBookingDate.ClientID %>">Date</label>

                    <asp:TextBox ID="txtBookingDate" runat="server"
                        TextMode="Date"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnTextChanged="BookingSelectionChanged">
                    </asp:TextBox>
                </div>

                <div class="booking-field">
                    <label for="<%= ddlBookingTime.ClientID %>">Time Slot</label>

                    <asp:DropDownList ID="ddlBookingTime" runat="server"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="BookingSelectionChanged">

                        <asp:ListItem Text="9:00 AM - 11:00 AM" Value="09:00|11:00" />
                        <asp:ListItem Text="11:00 AM - 1:00 PM" Value="11:00|13:00" />
                        <asp:ListItem Text="2:00 PM - 4:00 PM" Value="14:00|16:00" />
                        <asp:ListItem Text="4:00 PM - 6:00 PM" Value="16:00|18:00" />

                    </asp:DropDownList>
                </div>

            </div>

            <div class="seat-card">

                <div class="seat-card-header">
                    <div>
                        <h2>Choose Your Seat</h2>
                        <p>Select an available seat for your selected time slot.</p>
                    </div>
                </div>

                <div class="seat-legend">
                    <div class="legend-item">
                        <span class="seat-example available"></span>
                        <span>Available</span>
                    </div>

                    <div class="legend-item">
                        <span class="seat-example selected"></span>
                        <span>Selected</span>
                    </div>

                    <div class="legend-item">
                        <span class="seat-example occupied"></span>
                        <span>Occupied</span>
                    </div>
                </div>


<div class="seat-area">

    <asp:Repeater ID="rptSeats" runat="server"
        OnItemCommand="rptSeats_ItemCommand">

        <ItemTemplate>

            <asp:LinkButton ID="btnSelectSeat" runat="server"
                Text='<%# Eval("SeatNumber") %>'
                CommandName="SelectSeat"
                CommandArgument='<%# Eval("SeatID") %>'
                CausesValidation="false"
                Enabled='<%# Convert.ToBoolean(Eval("IsAvailable")) %>'
                CssClass='<%# Convert.ToBoolean(Eval("IsAvailable")) ? (Convert.ToBoolean(Eval("IsSelected")) ? "library-seat selected-seat" : "library-seat available-seat") : "library-seat occupied-seat" %>'>
            </asp:LinkButton>

        </ItemTemplate>

    </asp:Repeater>

</div>


                <div class="booking-action">

                    <div class="selected-seat-info">
                        <span>Selected Seat</span>

                        <strong>
                            <asp:Label ID="lblSelectedSeat" runat="server"
                                Text="None">
                            </asp:Label>
                        </strong>
                    </div>

                    <asp:Button ID="btnBookSeat" runat="server"
                        Text="Book Seat"
                        CssClass="book-seat-button"
                        OnClick="btnBookSeat_Click" />

                </div>

                <asp:Label ID="lblMessage" runat="server"
                    EnableViewState="false">
                </asp:Label>

            </div>

        </div>
    </div>

</asp:Content>
