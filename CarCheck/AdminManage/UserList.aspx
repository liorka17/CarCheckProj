<%@ Page Title="ניהול משתמשים" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true" CodeBehind="UserList.aspx.cs" Inherits="CarCheck.AdminManage.UserList" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server">
    <!-- DataTables (Bootstrap 4) מה-CDN -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/dataTables.bootstrap4.min.css" />
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4">ניהול משתמשים</h1>
    <a href="UserAddEdit.aspx" class="btn btn-info mb-3">הוספת משתמש</a>

    <div class="card shadow">
        <div class="card-body">
            <table class="table table-bordered table-striped table-hover" id="UsersTbl">
                <thead class="thead-light">
                    <tr>
                        <th style="width:80px">קוד</th>
                        <th>שם מלא</th>
                        <th>אימייל</th>
                        <th style="width:120px">תפקיד</th>
                        <th style="width:120px">ניהול</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="RptUsers" runat="server" OnItemCommand="RptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td><%# Eval("FullName") %></td>
                                <td><%# Eval("Email") %></td>
                                <td><%# Eval("Role") %></td>
                                <td>
                                    <div class="dropdown">
                                        <button class="btn btn-sm btn-secondary dropdown-toggle" type="button" data-toggle="dropdown">
                                            פעולות
                                        </button>
                                        <div class="dropdown-menu dropdown-menu-right">
                                            <a class="dropdown-item" href='UserAddEdit.aspx?Id=<%# Eval("Id") %>'>עריכה</a>
                                            <asp:LinkButton runat="server" CssClass="dropdown-item text-danger"
                                                CommandName="del" CommandArgument='<%# Eval("Id") %>'
                                                OnClientClick="return confirm('להסיר את המשתמש?');">
                                                הסרה
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server">
    <!-- DataTables מה-CDN (jQuery כבר נטען במאסטר) -->
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.8/js/dataTables.bootstrap4.min.js"></script>
    <script>
        $(function () {
            $('#UsersTbl').DataTable({
                autoWidth: true,
                lengthMenu: [[16, 32, 64, -1], [16, 32, 64, "הכל"]],
                order: [[0, 'desc']]
            });
        });
    </script>
</asp:Content>

<asp:Content ID="cUnder" ContentPlaceHolderID="CntUnderFooter" runat="server" />
