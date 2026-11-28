<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibTrack.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Login | LibTrack</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="CSS/style.css" rel="stylesheet" />
</head>

<body class="login-page">

    <form id="form1" runat="server">

        <div class="login-container">

            <!-- LibTrack Logo -->
            <div class="login-brand">
                <span class="brand-icon">L</span>
                <span class="brand-name">LibTrack</span>
            </div>

            <!-- Login Card -->
            <div class="login-card">

                <h1>Welcome back</h1>

                <p class="login-subtitle">
                    Sign in to continue
                </p>

                <!-- Email / Student ID -->
                <div class="form-group">

                    <label for="txtUsername">
                        Email / Student ID
                    </label>

                    <asp:TextBox
                        ID="txtUsername"
                        runat="server"
                        CssClass="form-input"
                        placeholder="Enter your email or student ID">
                    </asp:TextBox>

                </div>

                <!-- Password -->
                <div class="form-group">

                    <label for="txtPassword">
                        Password
                    </label>

                    <asp:TextBox
                        ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-input"
                        placeholder="Enter your password">
                    </asp:TextBox>

                </div>

                <!-- Forgot Password -->
                <div class="forgot-password-row">

                    <a href="#" class="forgot-password">
                        Forgot password?
                    </a>

                </div>

                <!-- Error Message -->
                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="login-error"
                    EnableViewState="false">
                </asp:Label>

                <!-- Login Button -->
                <asp:Button
                    ID="btnLogin"
                    runat="server"
                    Text="Login"
                    CssClass="login-button"
                    OnClick="btnLogin_Click" />

            </div>

        </div>

    </form>

</body>
</html>