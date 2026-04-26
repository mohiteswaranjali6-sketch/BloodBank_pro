<%@ Page Title="Admin Dashboard"
Language="C#"
MasterPageFile="~/Site.Master"
AutoEventWireup="true"
CodeBehind="AdminDashboard.aspx.cs"
Inherits="BloodBank_Pro.AdminDashboard" %>

<asp:Content ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<!-- CHART JS -->
<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

<div class="container mt-5">

<h2 class="text-danger text-center">Admin Dashboard</h2>

<br />

<!-- ALERT -->
<asp:Label ID="lblAlert" runat="server"
CssClass="text-danger font-weight-bold"></asp:Label>

<br /><br />

<!-- STOCK CHART -->
<h4 class="text-center text-danger">Blood Stock Overview</h4>
<canvas id="stockChart" height="100"></canvas>

<br /><br />

<!-- DONATION GRAPH -->
<h4 class="text-center text-danger">Monthly Donations</h4>
<canvas id="donationChart" height="100"></canvas>

</div>

<!-- CHART SCRIPT -->
<script>

var stockLabels = [];
var stockData = [];

var monthLabels = [];
var monthData = [];

// STOCK CHART
var ctx1 = document.getElementById('stockChart').getContext('2d');

var stockChart = new Chart(ctx1, {
    type: 'bar',
    data: {
        labels: stockLabels,
        datasets: [{
            label: 'Units Available',
            data: stockData,
            backgroundColor: 'rgba(220, 53, 69, 0.7)'
        }]
    }
});

// DONATION GRAPH
var ctx2 = document.getElementById('donationChart').getContext('2d');

var donationChart = new Chart(ctx2, {
    type: 'line',
    data: {
        labels: monthLabels,
        datasets: [{
            label: 'Donations',
            data: monthData,
            borderColor: 'green',
            fill: false
        }]
    }
});

</script>

</asp:Content>