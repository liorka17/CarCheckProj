<%@ Page Title="" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master" AutoEventWireup="true" CodeBehind="CarList.aspx.cs" Inherits="CarCheck.AdminManage.CarList" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server">
    <!-- DataTables (Bootstrap 4) מה-CDN -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/dataTables.bootstrap4.min.css" />
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4">ניהול רכבים</h1>
    <a href="CarAddEdit.aspx" class="btn btn-info mb-3">הוספת רכב</a>

    <div class="card shadow">
        <div class="card-body">
            <table class="table table-bordered table-striped table-hover" id="MainTbl">
                <thead class="thead-light">
                    <tr>
                        <th>קוד</th>
                        <th>מס' רכב</th>
                        <th>יצרן</th>
                        <th>דגם</th>
                        <th>שנת יצור</th>
                        <th>צבע</th>
                        <th>תאריך טסט</th>
                        <th>סוג דלק</th>
                        <th>ניהול</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="RptCars" runat="server" OnItemCommand="RptCars_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td><%# Eval("MisparRechev") %></td>
                                <td><%# Eval("TozeretNm") %></td>
                                <td><%# Eval("DegemNm") %></td>
                                <td><%# Eval("ShnatYitzur") %></td>
                                <td><%# Eval("TzevaRechev") %></td>
                                <td><%# Eval("TokefDt", "{0:yyyy-MM-dd}") %></td>
                                <td><%# Eval("SugDelekNm") %></td>
                                <td>
                                    <div class="dropdown">
                                        <button class="btn btn-sm btn-secondary dropdown-toggle" type="button" data-toggle="dropdown">
                                            פעולות
                                        </button>
                                        <div class="dropdown-menu dropdown-menu-right">
                                            <a class="dropdown-item" href='CarAddEdit.aspx?Id=<%# Eval("Id") %>'>עריכה</a>
                                            <asp:LinkButton runat="server" CssClass="dropdown-item text-danger"
                                                CommandName="del" CommandArgument='<%# Eval("Id") %>'
                                                OnClientClick="return confirm('לאשר הסרת הרכב');">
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
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.8/js/dataTables.bootstrap4.min.js"></script>
    <script>
        $(function () {
            $('#MainTbl').DataTable({
                autoWidth: true,
                lengthMenu: [[16, 32, 64, -1], [16, 32, 64, "הכל"]],
                order: [[0, 'desc']]
            });
        });
    </script>
</asp:Content>

<asp:Content ID="cUnder" ContentPlaceHolderID="CntUnderFooter" runat="server" />
