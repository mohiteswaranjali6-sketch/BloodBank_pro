<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master"
AutoEventWireup="true" CodeBehind="Reports.aspx.cs"
Inherits="BloodBank_Pro.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-5">

    <h2 class="text-center text-danger">System Reports</h2>

    <div class="row mt-4">

        <div class="col-md-6">
            <asp:Button ID="btnUsers" runat="server"
            Text="Users Report"
            CssClass="btn btn-danger btn-block"
            OnClick="btnUsers_Click" />
        </div>

        <div class="col-md-6">
            <asp:Button ID="btnRequests" runat="server"
            Text="Requests Report"
            CssClass="btn btn-danger btn-block"
            OnClick="btnRequests_Click" />
        </div>

    </div>

    <hr />

    <asp:GridView ID="gvReport" runat="server"
        CssClass="table table-bordered mt-3">
    </asp:GridView>

</div>

</asp:Content>