<%@ Page Title="Request Blood"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="RequestBlood.aspx.cs"
Inherits="BloodBank_Pro.RequestBlood" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container py-5">

<div class="card shadow col-md-6 mx-auto p-4">

<h3 class="text-danger text-center">

Blood Request Form

</h3>

<br>

<div class="form-group">

<label>Select Blood Group</label>

<asp:DropDownList ID="ddlBlood"
runat="server"
CssClass="form-control"/>

</div>


<div class="form-group">

<label>Units Required</label>

<asp:TextBox ID="txtUnits"
runat="server"
CssClass="form-control"/>

</div>


<br>


<asp:Button ID="btnRequest"
runat="server"
Text="Submit Request"
CssClass="btn btn-danger btn-block"
OnClick="btnRequest_Click"/>


<br>


<asp:Label ID="lblMsg"
runat="server"
Font-Bold="true"/>


</div>

</div>

</asp:Content>