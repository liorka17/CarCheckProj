<%@ Page Title="היסטוריית החיפושים שלי" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true" CodeBehind="MySearches.aspx.cs" Inherits="CarCheck.AdminManage.MySearches" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server">
    <!-- DataTables (Bootstrap 4) -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.8/css/dataTables.bootstrap4.min.css" />
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4">היסטוריית החיפושים שלי</h1>

    <div class="card shadow">
        <div class="card-body">

            <!-- סינון -->
            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtFrom">מתאריך</label>
                    <asp:TextBox ID="TxtFrom" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtTo">עד תאריך</label>
                    <asp:TextBox ID="TxtTo" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtPlate">סינון לפי מספר רכב</label>
                    <asp:TextBox ID="TxtPlate" runat="server" CssClass="form-control" MaxLength="10" placeholder="לדוגמה: 85925701" />
                </div>
                <div class="form-group col-md-3 d-flex align-items-end">
                    <asp:Button ID="BtnFilter" runat="server" CssClass="btn btn-primary mr-2" Text="סנן" OnClick="BtnFilter_Click" />
                    <asp:Button ID="BtnClear"  runat="server" CssClass="btn btn-outline-secondary" Text="נקה" OnClick="BtnClear_Click" />
                </div>
            </div>

            <!-- טבלה -->
            <asp:Panel ID="PnlTable" runat="server" Visible="false">
                <div class="table-responsive">
                    <table class="table table-bordered table-striped table-hover" id="MainTbl">
                        <thead class="thead-light">
                            <tr>
                                <th style="width:180px">תאריך</th>
                                <th>מספר רכב</th>
                                <th style="width:120px">CarId</th>
                                <th style="width:160px">פעולות</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="RptLogs" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("CreatedAt", "{0:yyyy-MM-dd HH:mm}") %></td>
                                        <td><%# Eval("MisparRechev") %></td>
                                        <td><%# CarIdOrDash(Eval("CarId")) %></td>
                                        <td>
                                            <a class="btn btn-sm btn-outline-primary"
                                               href='<%# ResolveUrl("~/AdminManage/SearchCar.aspx?plate=" + (Eval("MisparRechev") ?? "")) %>'>
                                                חפש שוב
                                            </a>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </asp:Panel>

            <asp:Panel ID="PnlEmpty" runat="server" Visible="false" CssClass="text-muted">
                אין נתונים לתצוגה.
            </asp:Panel>

        </div>
    </div>
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server">
    <!-- DataTables (jQuery נטען במאסטר) -->
    <script src="https://cdn.datatables.net/1.13.8/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.8/js/dataTables.bootstrap4.min.js"></script>
    <script>
        $(function () {
            var $tbl = $('#MainTbl');
            if ($tbl.length) {
                $tbl.DataTable({
                    autoWidth: true,
                    lengthMenu: [[16, 32, 64, -1], [16, 32, 64, "הכל"]],
                    order: [[0, 'desc']]
                });
            }
        });
    </script>
</asp:Content>

<asp:Content ID="cUnder" ContentPlaceHolderID="CntUnderFooter" runat="server" />
