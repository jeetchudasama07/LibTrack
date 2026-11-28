<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminProfile.aspx.cs"
    Inherits="LibTrack.AdminProfile" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="TitleContent"
    runat="server">

    Profile

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="admin-page">

        <div class="container py-4">

            <!-- Page Header -->

            <div class="mb-4">

                <h1 class="page-heading">
                    Profile
                </h1>

                <p class="page-description">
                    Manage your administrator account.
                </p>

            </div>


            <div class="row g-4">


                <!-- Basic Details -->

                <div class="col-12 col-lg-7">

                    <div class="simple-card">

                        <div class="mb-4">

                            <h4>
                                Basic Details
                            </h4>

                            <p class="card-description">
                                Your administrator account information.
                            </p>

                        </div>


                        <!-- Name -->

                        <div class="profile-field">

                            <label>
                                Full Name
                            </label>

                            <input type="text"
                                   class="form-control"
                                   value="Library Administrator" />

                        </div>


                        <!-- Email -->

                        <div class="profile-field">

                            <label>
                                Email Address
                            </label>

                            <input type="email"
                                   class="form-control"
                                   value="admin@libtrack.com" />

                        </div>


                        <!-- Role -->

                        <div class="profile-field">

                            <label>
                                Role
                            </label>

                            <input type="text"
                                   class="form-control"
                                   value="Administrator"
                                   readonly />

                        </div>


                        <button type="button"
                                class="btn btn-primary">

                            Save Changes

                        </button>

                    </div>

                </div>


                <!-- Change Password -->

                <div class="col-12 col-lg-5">

                    <div class="simple-card">

                        <div class="mb-4">

                            <h4>
                                Change Password
                            </h4>

                            <p class="card-description">
                                Update your account password.
                            </p>

                        </div>


                        <div class="profile-field">

                            <label>
                                Current Password
                            </label>

                            <input type="password"
                                   class="form-control"
                                   placeholder="Enter current password" />

                        </div>


                        <div class="profile-field">

                            <label>
                                New Password
                            </label>

                            <input type="password"
                                   class="form-control"
                                   placeholder="Enter new password" />

                        </div>


                        <div class="profile-field">

                            <label>
                                Confirm Password
                            </label>

                            <input type="password"
                                   class="form-control"
                                   placeholder="Confirm new password" />

                        </div>


                        <button type="button"
                                class="btn btn-primary">

                            Change Password

                        </button>

                    </div>

                </div>


            </div>


            <!-- Logout -->

            <div class="mt-4">

                <div class="simple-card logout-card">

                    <div>

                        <h4>
                            Sign Out
                        </h4>

                        <p class="card-description">
                            End your current administrator session.
                        </p>

                    </div>


                    <a href="Login.aspx"
                       class="btn btn-outline-danger">

                        Logout

                    </a>

                </div>

            </div>

        </div>

    </div>

</asp:Content>