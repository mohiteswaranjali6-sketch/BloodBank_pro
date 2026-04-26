<%@ Page Title="Donation History"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="AdminDonations.aspx.cs"
Inherits="BloodBank_Pro.AdminDonations" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container py-5">

<h2 class="text-danger text-center">

Donation History

</h2>

<br>


<asp:GridView ID="gvDonations"

runat="server"

CssClass="table table-bordered table-striped"

AutoGenerateColumns="false">

<Columns>

<asp:BoundField
DataField="donation_id"
HeaderText="ID"/>


<asp:BoundField
DataField="name"
HeaderText="User"/>


<asp:BoundField
DataField="group_name"
HeaderText="Blood Group"/>


<asp:BoundField
DataField="donation_date"
HeaderText="Date"/>


<asp:BoundField
DataField="status"
HeaderText="Status"/>


</Columns>

</asp:GridView>

</div>

</asp:Content>