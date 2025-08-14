<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="CarCheck.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" dir="rtl">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <title>CarCheck - הרשמה</title>

    <link rel="stylesheet" href="/AdminManage/css/simplebar.css" />
    <link href="https://fonts.googleapis.com/css2?family=Overpass:wght@300;400;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="/AdminManage/css/feather.css" />
    <link rel="stylesheet" href="/AdminManage/css/daterangepicker.css" />
    <link rel="stylesheet" href="/AdminManage/css/app-light.css" id="lightTheme" />
    <link rel="stylesheet" href="/AdminManage/css/app-dark.css" id="darkTheme" disabled="disabled" />
</head>
<body class="light rtl">
    <div class="wrapper vh-100">
        <div class="row align-items-center h-100">
            <form id="form1" runat="server" class="col-lg-6 col-md-8 col-10 mx-auto">
                <div class="mx-auto text-center my-4">
                    <a class="navbar-brand mx-auto mt-2 flex-fill text-center" href="Default.aspx">
                        <i class="fe fe-user-plus fe-32 text-primary"></i>
                    </a>
                    <h2 class="my-3">הרשמה</h2>
                </div>

                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div class="form-group">
                    <label for="TxtEmail">אימייל</label>
                    <asp:TextBox ID="TxtEmail" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group">
                    <label for="TxtUsername">שם משתמש</label>
                    <asp:TextBox ID="TxtUsername" runat="server" CssClass="form-control"  />
                </div>

                <div class="form-group">
                    <label for="TxtFullName">שם מלא</label>
                    <asp:TextBox ID="TxtFullName" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group">
                    <label for="TxtPhone">טלפון</label>
                    <asp:TextBox ID="TxtPhone" runat="server" CssClass="form-control" />
                </div>

                <hr class="my-4" />

                <div class="form-row">
                    <div class="form-group col-md-6">
                        <label for="TxtPass">סיסמה</label>
                        <asp:TextBox ID="TxtPass" runat="server" TextMode="Password" CssClass="form-control" />
                    </div>
                    <div class="form-group col-md-6">
                        <label for="TxtPass2">אישור סיסמה</label>
                        <asp:TextBox ID="TxtPass2" runat="server" TextMode="Password" CssClass="form-control" />
                    </div>
                </div>

                <asp:Button ID="BtnRegister" runat="server" Text="הרשמה"
                    CssClass="btn btn-lg btn-primary btn-block" OnClick="BtnRegister_Click" />

                <p class="mt-5 mb-3 text-muted text-center">&copy; 2025</p>
            </form>
        </div>
    </div>

    <script src="/AdminManage/js/jquery.min.js"></script>
    <script src="/AdminManage/js/popper.min.js"></script>
    <script src="/AdminManage/js/moment.min.js"></script>
    <script src="/AdminManage/js/bootstrap.min.js"></script>
    <script src="/AdminManage/js/simplebar.min.js"></script>
    <script src="/AdminManage/js/daterangepicker.js"></script>
    <script src="/AdminManage/js/jquery.stickOnScroll.js"></script>
    <script src="/AdminManage/js/tinycolor-min.js"></script>
    <script src="/AdminManage/js/config.js"></script>
    <script src="/AdminManage/js/apps.js"></script>
</body>
</html>