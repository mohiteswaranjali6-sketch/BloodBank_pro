<%@ Page Title="Register"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="Register.aspx.cs"
Inherits="BloodBank_Pro.Register" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">


<div class="container py-5">

<div class="card shadow col-md-6 mx-auto p-4">

<h3 class="text-danger text-center">

User Registration

</h3>

<br>


<div class="form-group">

<label>Name</label>

<asp:TextBox ID="txtName"
runat="server"
CssClass="form-control"/>

</div>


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


<div class="form-group">

<label>Phone</label>

<asp:TextBox ID="txtPhone"
runat="server"
CssClass="form-control"/>

</div>


<div class="form-group">

<label>Age</label>

<asp:TextBox ID="txtAge"
runat="server"
CssClass="form-control"/>

</div>


<div class="form-group">

<label>Blood Group</label>

<asp:DropDownList ID="ddlBlood"
runat="server"
CssClass="form-control"/>

</div>


<div class="form-group">

<label>Health Status</label>

<asp:DropDownList ID="ddlHealth"
runat="server"
CssClass="form-control"/>

</div>


<br>


<asp:Button ID="btnRegister"
runat="server"
Text="Register"
CssClass="btn btn-danger btn-block"
OnClick="btnRegister_Click"/>


<br>


<asp:Label ID="lblMsg"
runat="server"
Font-Bold="true"/>


</div>

</div>

</asp:Content>