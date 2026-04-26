<%@ Page Title="User Dashboard"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="UserDashboard.aspx.cs"
Inherits="BloodBank_Pro.UserDashboard" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="dashboard-banner d-flex align-items-center">

<div class="container text-center text-white">

<h1 class="display-4 font-weight-bold">
Welcome
<asp:Label ID="lblName" runat="server"/>
</h1>

<p class="lead">
You can request blood and check stock availability
</p>

</div>

</div>

<div class="container py-5">

<div class="row text-center">

<!-- REQUEST BLOOD -->
<div class="col-md-6 mb-4">
<div class="card shadow p-4">

<i class="fas fa-tint fa-3x text-danger mb-3"></i>

<h4>Request Blood</h4>

<p>Request blood during emergency</p>

<a href="RequestBlood.aspx"
class="btn btn-danger btn-block">
Request Blood
</a>

</div>
</div>

<!-- VIEW STOCK -->
<div class="col-md-6 mb-4">
<div class="card shadow p-4">

<i class="fas fa-chart-bar fa-3x text-danger mb-3"></i>

<h4>View Stock</h4>

<p>Check available blood units</p>

<a href="Stock.aspx"
class="btn btn-danger btn-block">
View Stock
</a>

</div>
</div>

</div>

<div class="text-center mt-4">

<asp:Button ID="btnLogout"
runat="server"
Text="Logout"
CssClass="btn btn-outline-danger px-5"
OnClick="btnLogout_Click"/>

</div>

</div>

<style>
.dashboard-banner{
height:45vh;
background:
linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
url('Content/images/dashboard1.jpg');
background-size:cover;
background-position:center;
}
.card{
border-radius:12px;
transition:.3s;
}
.card:hover{
transform:translateY(-8px);
}
</style>

</asp:Content>