<%@ Page Title="משתמש – הוספה/עריכה" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true" CodeBehind="UserAddEdit.aspx.cs" Inherits="CarCheck.AdminManage.UserAddEdit" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4"><asp:Literal ID="LitTitle" runat="server" /></h1>

    <div class="card shadow">
        <div class="card-body">
            <asp:HiddenField ID="HfId" runat="server" />

            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtUsername">שם משתמש</label>
                    <asp:TextBox ID="TxtUsername" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtFullName">שם מלא</label>
                    <asp:TextBox ID="TxtFullName" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtEmail">אימייל</label>
                    <asp:TextBox ID="TxtEmail" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtPhone">טלפון</label>
                    <asp:TextBox ID="TxtPhone" runat="server" CssClass="form-control" />
                </div>
            </div>

            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="DdlRole">תפקיד</label>
                    <asp:DropDownList ID="DdlRole" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Admin" Value="admin"></asp:ListItem>
                        <asp:ListItem Text="Viewer" Value="viewer"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-group col-md-3 d-flex align-items-center">
                    <div class="custom-control custom-switch mt-4">
                        <asp:CheckBox ID="ChkActive" runat="server" CssClass="custom-control-input" />
                        <label class="custom-control-label" for="ChkActive">פעיל</label>
                    </div>
                </div>
            </div>

            <hr />
            <h6 class="mb-3">סיסמה</h6>
            <div class="alert alert-secondary">
                בהוספה: חובה להזין סיסמה. בעריכה: השאר ריק כדי לא לשנות.
            </div>
            <div class="form-row">
                <div class="form-group col-md-3">
                    <label for="TxtNewPass">סיסמה חדשה</label>
                    <asp:TextBox ID="TxtNewPass" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
                <div class="form-group col-md-3">
                    <label for="TxtNewPass2">אישור סיסמה</label>
                    <asp:TextBox ID="TxtNewPass2" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
            </div>

            <div class="d-flex">
                <asp:Button ID="BtnSave" runat="server" Text="שמירה" CssClass="btn btn-primary mr-2" OnClick="BtnSave_Click" />
                <a href="<%= ResolveUrl("~/AdminManage/UserList.aspx") %>" class="btn btn-secondary">ביטול / חזרה</a>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server"></asp:Content>
<asp:Content ID="cUnder"  ContentPlaceHolderID="CntUnderFooter" runat="server" />
