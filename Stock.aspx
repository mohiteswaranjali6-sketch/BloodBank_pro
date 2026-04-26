<%@ Page Title="Blood Stock"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="Stock.aspx.cs"
Inherits="BloodBank_Pro.Stock" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container py-5">

<h2 class="text-center mb-5 text-danger">

Available Blood Stock

</h2>


<div class="row"
id="stockContainer"
runat="server">

</div>


</div>

</asp:Content>