<%@ Page Title="רכב – הוספה/עריכה" Language="C#"
    MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true"
    CodeBehind="CarAddEdit.aspx.cs"
    Inherits="CarCheck.AdminManage.CarAddEdit" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4"><asp:Literal ID="LitTitle" runat="server" /></h1>

    <asp:ValidationSummary ID="ValSum" runat="server" CssClass="alert alert-danger" />

    <div class="card shadow">
        <div class="card-body">
            <asp:HiddenField ID="HfId" runat="server" />

            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtPlate">מספר רכב</label>
                    <asp:TextBox ID="TxtPlate" runat="server" CssClass="form-control" MaxLength="10" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="TxtPlate" ErrorMessage="מספר רכב חובה" CssClass="text-danger" Display="Dynamic" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtMaker">יצרן</label>
                    <asp:TextBox ID="TxtMaker" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtModel">דגם</label>
                    <asp:TextBox ID="TxtModel" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtYear">שנת יצור</label>
                    <asp:TextBox ID="TxtYear" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtColor">צבע</label>
                    <asp:TextBox ID="TxtColor" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtTokef">טסט עד</label>
                    <asp:TextBox ID="TxtTokef" runat="server" CssClass="form-control" TextMode="Date" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtFuel">סוג דלק</label>
                    <asp:TextBox ID="TxtFuel" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group col-md-3">
                    <label for="TxtMisgeret">מסגרת (שלדה)</label>
                    <asp:TextBox ID="TxtMisgeret" runat="server" CssClass="form-control" />
                </div>
            </div>

            <!-- שדות נוספים – אם קיימים אצלך בטבלה -->
            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtBaalut">בעלות</label>
                    <asp:TextBox ID="TxtBaalut" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtSug">סוג רכב</label>
                    <asp:TextBox ID="TxtSug" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtEngine">נפח מנוע</label>
                    <asp:TextBox ID="TxtEngine" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtMakerId">זהות יצרן</label>
                    <asp:TextBox ID="TxtMakerId" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="d-flex">
                <asp:Button ID="BtnSave" runat="server" Text="שמירה" CssClass="btn btn-primary mr-2" OnClick="BtnSave_Click" />
                <a href="<%= ResolveUrl("~/AdminManage/CarList.aspx") %>" class="btn btn-secondary">ביטול / חזרה</a>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server"></asp:Content>
<asp:Content ID="cUnder"  ContentPlaceHolderID="CntUnderFooter" runat="server" />
