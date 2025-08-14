<%@ Page Title="חיפוש רכב" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true" CodeBehind="SearchCar.aspx.cs" Inherits="CarCheck.AdminManage.SearchCar" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4">חיפוש רכב</h1>

    <div class="card shadow">
        <div class="card-body">
            <div class="form-row">
                <div class="form-group col-md-4">
                    <label for="TxtPlate">מספר רכב</label>
                    <asp:TextBox ID="TxtPlate" runat="server" CssClass="form-control" MaxLength="10" placeholder="לדוגמה: 1234567"></asp:TextBox>
                </div>
                <div class="form-group col-md-2 d-flex align-items-end">
                    <asp:Button ID="BtnSearch" runat="server" Text="חפש" CssClass="btn btn-primary btn-block" OnClick="BtnSearch_Click" />
                </div>
            </div>

            <asp:Panel ID="PnlResult" runat="server" Visible="false">
                <hr />
                <h6 class="mb-3">תוצאה</h6>
                <div class="table-responsive">
                    <table class="table table-bordered table-striped table-hover mb-3">
                        <tbody>
                            <tr><th style="width:25%">מספר רכב</th>   <td><asp:Label ID="LblMispar"    runat="server" /></td></tr>
                            <tr><th>יצרן</th>                        <td><asp:Label ID="LblTozeret"   runat="server" /></td></tr>
                            <tr><th>דגם</th>                         <td><asp:Label ID="LblDegem"     runat="server" /></td></tr>
                            <tr><th>שנת יצור</th>                   <td><asp:Label ID="LblShana"     runat="server" /></td></tr>
                            <tr><th>צבע</th>                        <td><asp:Label ID="LblTzeva"     runat="server" /></td></tr>
                            <tr><th>טסט עד</th>                     <td><asp:Label ID="LblTokef"     runat="server" /></td></tr>
                            <tr><th>בעלות</th>                      <td><asp:Label ID="LblBaalut"    runat="server" /></td></tr>
                            <tr><th>סוג רכב</th>                    <td><asp:Label ID="LblSug"       runat="server" /></td></tr>
                            <tr><th>מבחן אחרון</th>                 <td><asp:Label ID="LblMivchan"   runat="server" /></td></tr>
                            <tr><th>נפח מנוע</th>                   <td><asp:Label ID="LblNefah"     runat="server" /></td></tr>
                            <tr><th>דלק</th>                        <td><asp:Label ID="LblDelek"     runat="server" /></td></tr>
                            <tr><th>מסגרת</th>                      <td><asp:Label ID="LblMisgeret"  runat="server" /></td></tr>
                            <tr><th>זהות יצרן</th>                   <td><asp:Label ID="LblZehYetzer" runat="server" /></td></tr>
                        </tbody>
                    </table>
                </div>

                <div class="d-flex">
                    <asp:Button ID="BtnSaveCar"    runat="server" Text="שמור לרשימת הרכבים" CssClass="btn btn-success mr-2" OnClick="BtnSaveCar_Click" />
                    <asp:Button ID="BtnSaveSearch" runat="server" Text="שמור להיסטוריית החיפושים" CssClass="btn btn-outline-primary" OnClick="BtnSaveSearch_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server"></asp:Content>
<asp:Content ID="cUnder"  ContentPlaceHolderID="CntUnderFooter" runat="server" />
