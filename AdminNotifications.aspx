<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminNotifications.aspx.cs"
    Inherits="LibTrack.AdminNotifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Notifications
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-page">
        <div class="container py-4">

            <!-- Page Header -->
            <div class="d-flex justify-content-between align-items-start mb-4 flex-wrap gap-3">

                <div>
                    <h1 class="page-heading">Notifications</h1>
                    <p class="page-description">
                        Create and manage important library announcements.
                    </p>
                </div>

                <asp:Button
                    ID="btnNewNotification"
                    runat="server"
                    Text="+ New Notification"
                    CssClass="btn btn-primary"
                    OnClick="btnNewNotification_Click" />

            </div>

            <!-- Summary Cards -->
            <div class="row g-3 mb-4">

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Total Notifications</p>
                        <h3>
                            <asp:Label ID="lblTotal" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Unread</p>
                        <h3>
                            <asp:Label ID="lblUnread" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

                <div class="col-12 col-sm-4">
                    <div class="simple-card">
                        <p>Sent This Month</p>
                        <h3 class="summary-green">
                            <asp:Label ID="lblSentMonth" runat="server" Text="0" />
                        </h3>
                    </div>
                </div>

            </div>

            <!-- Message -->
            <asp:Label
                ID="lblMessage"
                runat="server"
                EnableViewState="false" />

            <!-- Create Notification Form -->
            <asp:Panel
                ID="pnlCompose"
                runat="server"
                CssClass="simple-card mb-4"
                Visible="false">

                <h4 class="mb-3">Create New Notification</h4>

                <div class="mb-3">
                    <label class="form-label">Notification Title</label>

                    <asp:TextBox
                        ID="txtTitle"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="150"
                        placeholder="Enter notification title">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Message</label>

                    <asp:TextBox
                        ID="txtMessage"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="4"
                        MaxLength="1000"
                        placeholder="Write your announcement here">
                    </asp:TextBox>
                </div>

                <div class="d-flex gap-2 flex-wrap">

                    <asp:Button
    ID="btnPublish"
    runat="server"
    Text="Publish Notification"
    CssClass="btn btn-primary"
    OnClick="btnPublish_Click" />

                    <asp:Button
                        ID="btnCancel"
                        runat="server"
                        Text="Cancel"
                        CssClass="btn btn-outline-secondary"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />

                </div>

            </asp:Panel>

            <!-- Recent Notifications -->
            <div class="simple-card">

                <div class="mb-3">
                    <h4>Recent Notifications</h4>
                    <p class="card-description">
                        Announcements published to students.
                    </p>
                </div>

                <asp:Repeater
                    ID="rptAnnouncements"
                    runat="server">

                    <ItemTemplate>

                        <div class="admin-notification-item">

                            <div class="notification-icon">!</div>

                            <div class="notification-content">

                                <h5><%#: Eval("Title") %></h5>

                                <p><%#: Eval("Message") %></p>

                                <span>
                                    <%# Eval("NotificationDate", "{0:dd MMM yyyy · hh:mm tt}") %>
                                    &nbsp;|&nbsp;
                                    <%#: Eval("RecipientCount") %> students
                                    &nbsp;|&nbsp;
                                    <%#: Eval("UnreadCount") %> unread
                                </span>

                            </div>

                            <span class="status-badge status-active">
                                Published
                            </span>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

                <asp:Panel
                    ID="pnlNoAnnouncements"
                    runat="server"
                    Visible="false">

                    <p class="text-muted mb-0">
                        No announcements have been published yet.
                    </p>

                </asp:Panel>

            </div>

        </div>
    </div>

</asp:Content>
