<%@ Page Title="Users"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="AdminUsers.aspx.cs"
Inherits="BloodBank_Pro.AdminUsers" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container py-5">

<h2 class="text-danger text-center">

Registered Users

</h2>

<br>


<asp:GridView ID="gvUsers"

runat="server"

CssClass="table table-bordered table-striped"

AutoGenerateColumns="false">

<Columns>

<asp:BoundField
DataField="user_id"
HeaderText="ID"/>


<asp:BoundField
DataField="name"
HeaderText="Name"/>


<asp:BoundField
DataField="email"
HeaderText="Email"/>


<asp:BoundField
DataField="group_name"
HeaderText="Blood Group"/>


<asp:BoundField
DataField="age"
HeaderText="Age"/>


<asp:BoundField
DataField="health_name"
HeaderText="Health"/>


<asp:BoundField
DataField="role_name"
HeaderText="Role"/>

</Columns>

</asp:GridView>

</div>

</asp:Content>