<%@ Page Title="Home"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="Default.aspx.cs"
Inherits="BloodBank_Pro._Default" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<!-- HERO SECTION -->

<div class="hero-slide">

<div class="hero-content text-center text-white">

<h1 class="display-4 font-weight-bold">
Find Blood Save Lives
</h1>

<p class="lead">
Fast and reliable blood availability system
</p>

<a href="Register.aspx"
class="btn btn-danger btn-lg px-4 mr-3">
Register
</a>

<a href="Login.aspx"
class="btn btn-light btn-lg px-4">
Login
</a>

</div>

</div>

<!-- FEATURES -->

<div class="container py-5">

<div class="row text-center">

<!-- REQUEST BLOOD -->
<div class="col-md-6">

<div class="feature-box shadow p-4">

<i class="fas fa-heartbeat fa-3x text-danger mb-3"></i>

<h4>Request Blood</h4>

<p>Request blood easily in emergency.</p>

<a href="RequestBlood.aspx"
class="btn btn-danger btn-block">
Request Blood
</a>

</div>

</div>

<!-- LIVE STOCK -->
<div class="col-md-6">

<div class="feature-box shadow p-4">

<i class="fas fa-chart-bar fa-3x text-danger mb-3"></i>

<h4>Live Stock</h4>

<p>Check available blood units instantly.</p>

<a href="Stock.aspx"
class="btn btn-danger btn-block">
View Stock
</a>

</div>

</div>

</div>

</div>

<style>

/* FULL WIDTH HERO */
.hero-slide{
height:90vh;
width:100%;
background:
linear-gradient(rgba(0,0,0,0.6), rgba(0,0,0,0.6)),
url('Content/images/blood1.jpg') center center / cover no-repeat;

display:flex;
justify-content:center;
align-items:center;
}

/* CENTER CONTENT PERFECTLY */
.hero-content{
max-width:700px;
}

/* FEATURES */
.feature-box{
border-radius:10px;
transition:.2s;
}

.feature-box:hover{
transform:translateY(-10px);
}

</style>

</asp:Content>