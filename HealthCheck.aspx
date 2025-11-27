<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCheck.aspx.cs" Inherits="HealthCheck" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>System Health Check</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; }
        .status { background: #f0f8ff; padding: 20px; border-radius: 8px; border-left: 4px solid #007bff; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>System Health Check</h2>
        <div class="status">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>