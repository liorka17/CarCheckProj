<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CarCheck.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" dir="rtl">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <title>CarCheck - התחברות</title>

    <!-- סטיילים מתוך AdminManage -->
    <link rel="stylesheet" href="/AdminManage/css/simplebar.css" />
    <link href="https://fonts.googleapis.com/css2?family=Overpass:wght@300;400;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="/AdminManage/css/feather.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link rel="stylesheet" href="/AdminManage/css/daterangepicker.css" />
    <link rel="stylesheet" href="/AdminManage/css/app-light.css" id="lightTheme" disabled="disabled" />
    <link rel="stylesheet" href="/AdminManage/css/app-dark.css" id="darkTheme" />
</head>
<body class="dark rtl">
    <div class="wrapper vh-100">
        <div class="row align-items-center h-100">
            <form class="col-lg-3 col-md-4 col-10 mx-auto text-center" id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <asp:HyperLink ID="HomeLink" runat="server"
                    NavigateUrl="~/Login.aspx"
                    CssClass="navbar-brand mx-auto mt-2 flex-fill text-center">
                    <i class="fas fa-car fa-3x text-primary"></i>
                </asp:HyperLink>

                <h1 class="h6 mb-3">התחברות למערכת חיפוש פרטי רכב</h1>

                <div class="form-group">
                    <label for="TxtEmail" class="sr-only">כתובת מייל</label>
                    <asp:TextBox ID="TxtEmail" runat="server" placeholder="נא הזן מייל" CssClass="form-control form-control-lg" />
                </div>
                <div class="form-group">
                    <label for="TxtPass" class="sr-only">סיסמה</label>
                    <asp:TextBox ID="TxtPass" runat="server" placeholder="נא הזן סיסמה" TextMode="Password" CssClass="form-control form-control-lg" />
                </div>

                <div class="checkbox mb-3 text-right">
                    <asp:CheckBox ID="Rememberme" runat="server" Text="זכור אותי" TextAlign="Right" />
                </div>

                <asp:Button runat="server" ID="BtnLogin" Text="התחבר" CssClass="btn btn-lg btn-primary btn-block" OnClick="BtnLogin_Click" />

                <p class="mt-5 mb-3 text-muted">&copy; 2025</p>
            </form>
        </div>
    </div>

    <!-- סקריפטים מתוך AdminManage -->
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
