<%@ Page Title="Notifications | LibTrack" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Notifications.aspx.cs"
    Inherits="LibTrack.Notifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Notifications | LibTrack
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="notifications-page">

        <div class="notifications-container">

            <!-- Page Header -->
            <div class="notifications-header">

                <div>
                    <h1>Notifications</h1>
                    <p>Stay updated with your latest library activities.</p>
                </div>

                <span class="notification-count">
                    <asp:Label ID="lblUnreadCount" runat="server" Text="0" />
                    Unread
                </span>

            </div>

            <!-- Notification List -->
            <div class="notifications-card">

                <asp:Repeater ID="rptNotifications" runat="server">

                    <ItemTemplate>

                        <div class='<%# GetNotificationCss(Eval("IsRead")) %>'>

                            <div class="full-notification-icon">
                                !
                            </div>

                            <div class="full-notification-content">

                                <div class="notification-title-row">

                                    <h2>
                                        <%#: Eval("Title") %>
                                    </h2>

                                    <span>
                                        <%# Eval("NotificationDate", "{0:dd MMM yyyy}") %>
                                    </span>

                                </div>

                                <p>
                                    <%#: Eval("Message") %>
                                </p>

                            </div>

                        </div>

                    </ItemTemplate>

                    <FooterTemplate>

                        <% if (rptNotifications.Items.Count == 0) { %>

                            <div class="full-notification">
                                <div class="full-notification-content">
                                    <h2>No notifications yet</h2>
                                    <p>Your library updates will appear here.</p>
                                </div>
                            </div>

                        <% } %>

                    </FooterTemplate>

                </asp:Repeater>

    <asp:Panel ID="pnlNoNotifications" runat="server" Visible="false">

    <div class="full-notification">
        <div class="full-notification-content">
            <h2>No notifications yet</h2>
            <p>Your library updates will appear here.</p>
        </div>
    </div>

</asp:Panel>

            </div>

        </div>

    </div>

</asp:Content>
