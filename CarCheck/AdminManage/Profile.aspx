<%@ Page Title="הפרופיל שלי" Language="C#" MasterPageFile="~/AdminManage/AdminPage.Master"
    AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="CarCheck.AdminManage.Profile" %>

<asp:Content ID="cHead" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="cMain" ContentPlaceHolderID="MainCnt" runat="server">
    <h1 class="mb-4">הפרופיל שלי</h1>

    <div class="row">
      <div class="col-lg-8">
        <div class="card shadow mb-4">
          <div class="card-body">
            <asp:ValidationSummary ID="ValSummary" runat="server" CssClass="alert alert-danger" />
            <div class="form-row">
              <div class="form-group col-md-6">
                <label for="TxtFull">שם מלא</label>
                <asp:TextBox ID="TxtFull" runat="server" CssClass="form-control" />
              </div>
              <div class="form-group col-md-6">
                <label for="TxtUser">שם משתמש</label>
                <asp:TextBox ID="TxtUser" runat="server" CssClass="form-control" />
              </div>
            </div>

            <div class="form-row">
              <div class="form-group col-md-6">
                <label for="TxtEmail">אימייל</label>
                <asp:TextBox ID="TxtEmail" runat="server" CssClass="form-control" />
              </div>
              <div class="form-group col-md-6">
                <label for="TxtPhone">טלפון</label>
                <asp:TextBox ID="TxtPhone" runat="server" CssClass="form-control" />
              </div>
            </div>

            <div class="form-group">
              <div class="alert alert-secondary mb-2">השאר ריק אם אינך מעוניין לשנות.</div>
              <div class="form-row">
                <div class="form-group col-md-6">
                  <label for="TxtNewPass">סיסמה חדשה</label>
                  <asp:TextBox ID="TxtNewPass" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
                <div class="form-group col-md-6">
                  <label for="TxtNewPass2">אישור סיסמה</label>
                  <asp:TextBox ID="TxtNewPass2" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
              </div>
            </div>

            <div class="d-flex">
              <asp:Button ID="BtnSave" runat="server" Text="שמירת פרופיל" CssClass="btn btn-primary mr-2" OnClick="BtnSave_Click" />
              <a href="<%= ResolveUrl("~/AdminManage/SearchCar.aspx") %>" class="btn btn-secondary">חזרה</a>
            </div>
          </div>
        </div>
      </div>

      <div class="col-lg-4">
        <div class="card shadow">
          <div class="card-body text-center">
            <div class="avatar avatar-xl mb-3">
              <asp:Image ID="ImgPreview" runat="server" CssClass="avatar-img rounded-circle" ImageUrl="~/AdminManage/assets/avatars/face-1.jpg" />
            </div>
            <div class="custom-file text-left">
              <asp:FileUpload ID="FileAvatar" runat="server" CssClass="custom-file-input" />
              <label class="custom-file-label" for="FileAvatar">בחירת קובץ</label>
            </div>
            <small class="form-text text-muted mt-2">תמיכה: JPG/PNG עד ~5MB</small>
          </div>
        </div>
      </div>
    </div>

    <asp:HiddenField ID="HfUid" runat="server" />
</asp:Content>

<asp:Content ID="cFooter" ContentPlaceHolderID="CntFooter" runat="server"></asp:Content>
<asp:Content ID="cUnder"  ContentPlaceHolderID="CntUnderFooter" runat="server" />
