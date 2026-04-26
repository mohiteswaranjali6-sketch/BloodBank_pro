<%@ Page Title="Donor Management" Language="C#" MasterPageFile="~/Site.Master"
AutoEventWireup="true" CodeBehind="AdminDonors.aspx.cs"
Inherits="BloodBank_Pro.AdminDonors" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-5">

    <h2 class="text-center text-danger mb-4">Add Donor</h2>

    <div class="row">

        <div class="col-md-3">
            <asp:TextBox ID="txtName" runat="server"
            CssClass="form-control" Placeholder="Donor Name"></asp:TextBox>
        </div>

        <div class="col-md-3">
            <asp:TextBox ID="txtPhone" runat="server"
            CssClass="form-control" Placeholder="Phone"></asp:TextBox>
        </div>

        <div class="col-md-3">
            <asp:DropDownList ID="ddlBlood" runat="server"
            CssClass="form-control"></asp:DropDownList>
        </div>

        <div class="col-md-3">
            <asp:Button ID="btnAdd" runat="server" Text="Add Donor"
            CssClass="btn btn-danger btn-block"
            OnClick="btnAdd_Click"/>
        </div>

    </div>

    <hr />

    <h4 class="text-center mt-4">Donor List</h4>

    <asp:GridView ID="gvDonors" runat="server"
        CssClass="table table-bordered table-striped mt-3"
        AutoGenerateColumns="true">
    </asp:GridView>

</div>

</asp:Content>