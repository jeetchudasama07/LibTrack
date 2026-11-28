<%@ Page Title="Books | LibTrack" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Books.aspx.cs"
    Inherits="LibTrack.Books" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Books | LibTrack
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="books-page">
        <div class="books-container">

            <!-- Page Header -->
            <div class="books-page-header">
                <div>
                    <h1>Books</h1>
                    <p>Search and explore books available in the library.</p>
                </div>
            </div>

            <!-- Search and Filter -->
            <div class="books-search-area">

                <div class="books-search-box">
                    <span class="search-icon">⌕</span>

                    <asp:TextBox
                        ID="txtSearch"
                        runat="server"
                        CssClass="books-search-input"
                        placeholder="Search books by title, author or ISBN...">
                    </asp:TextBox>
                </div>

                <asp:DropDownList
                    ID="ddlCategory"
                    runat="server"
                    CssClass="books-filter">
                </asp:DropDownList>

                <asp:Button
                    ID="btnSearch"
                    runat="server"
                    Text="Search"
                    CssClass="book-view-button"
                    OnClick="btnSearch_Click" />

            </div>

            <!-- Books Count -->
            <div class="books-result-info">
                <span>Available Books</span>

                <asp:Label
                    ID="lblBookCount"
                    runat="server"
                    CssClass="books-count">
                </asp:Label>
            </div>

            <!-- Error Message -->
            <asp:Label
                ID="lblMessage"
                runat="server"
                ForeColor="Red">
            </asp:Label>

            <!-- Books Grid -->
            <div class="books-grid">

                <asp:Repeater ID="rptBooks" runat="server">

                    <ItemTemplate>

                        <div class="book-card">

                            <div class="book-cover">
                                <span><%#: Eval("Title") %></span>
                            </div>

                            <div class="book-card-content">

                                <span class="book-category">
                                    <%#: Eval("Category") %>
                                </span>

                                <h2>
                                    <%#: Eval("Title") %>
                                </h2>

                                <p class="book-card-author">
                                    <%#: Eval("Author") %>
                                </p>

                                <p class="book-isbn">
                                    ISBN: <%#: Eval("ISBN") %>
                                </p>

                                <div class="book-card-footer">

                                    <asp:Label
                                        ID="lblAvailability"
                                        runat="server"
                                        Text='<%# Eval("Availability") %>'
                                        CssClass='<%# GetAvailabilityClass(Eval("Availability")) %>'>
                                    </asp:Label>

                                    <a href='BookDetails.aspx?BookID=<%# Eval("BookID") %>'
                                       class="book-view-button">
                                        View
                                    </a>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>

            <!-- Empty Result Message -->
            <asp:Panel ID="pnlNoBooks" runat="server" Visible="false">
                <p>No books found. Try another search.</p>
            </asp:Panel>

        </div>
    </div>

</asp:Content>
