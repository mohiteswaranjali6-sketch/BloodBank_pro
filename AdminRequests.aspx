<%@ Page Title="Admin Requests"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="AdminRequests.aspx.cs"
Inherits="BloodBank_Pro.AdminRequests" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<div class="container mt-5">

<h2 class="text-danger text-center">Blood Requests</h2>

<br />

<asp:GridView ID="gvRequests" runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False"
OnRowCommand="gvRequests_RowCommand">

<Columns>

<asp:BoundField DataField="request_id" HeaderText="ID" />
<asp:BoundField DataField="name" HeaderText="User" />
<asp:BoundField DataField="group_name" HeaderText="Blood Group" />
<asp:BoundField DataField="units_required" HeaderText="Units" />
<asp:BoundField DataField="status" HeaderText="Status" />

<asp:TemplateField HeaderText="Action">
<ItemTemplate>

<asp:Button ID="btnApprove" runat="server"
Text="Approve"
CssClass="btn btn-success btn-sm"
CommandName="approve"
CommandArgument='<%# Eval("request_id") %>' />

<asp:Button ID="btnReject" runat="server"
Text="Reject"
CssClass="btn btn-danger btn-sm"
CommandName="reject"
CommandArgument='<%# Eval("request_id") %>' />

</ItemTemplate>
</asp:TemplateField>

</Columns>

</asp:GridView>

</div>

</asp:Content>