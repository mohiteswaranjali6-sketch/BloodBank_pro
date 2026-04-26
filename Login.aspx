<%@ Page Title="Login"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="Login.aspx.cs"
Inherits="BloodBank_Pro.Login" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container py-5">

<div class="card shadow col-md-5 mx-auto p-4">

<h3 class="text-danger text-center">
User Login
</h3>

<br>

<div class="form-group">
<label>Email</label>
<asp:TextBox ID="txtEmail"
runat="server"
CssClass="form-control"/>
</div>

<div class="form-group">
<label>Password</label>
<asp:TextBox ID="txtPassword"
runat="server"
TextMode="Password"
CssClass="form-control"/>
</div>

<br>

<asp:Button ID="btnLogin"
runat="server"
Text="Login"
CssClass="btn btn-danger btn-block"
OnClick="btnLogin_Click"/>

<br>

<asp:Label ID="lblMsg"
runat="server"
Font-Bold="true"
CssClass="text-danger"/>

</div>

</div>

</asp:Content>