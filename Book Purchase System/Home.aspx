<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Home</title>
</head>

<body style="font-family: Arial;">

    <form id="form1" runat="server">

        <div>

            <div style="display: flex; justify-content: center;">
                <h1>Inogic Book Store</h1>
            </div>

            <br />

            <div style="display: flex; justify-content: center; gap: 40px; font-size: 20px;">

                <asp:HyperLink ID="HomePage" runat="server" NavigateUrl="Inventory.aspx">Inventory</asp:HyperLink>

                <asp:HyperLink ID="Customer" runat="server" NavigateUrl="Customer.aspx">Customer</asp:HyperLink>

                <asp:HyperLink ID="Order" runat="server" NavigateUrl="Order.aspx">Order</asp:HyperLink>

                <asp:HyperLink ID="Report" runat="server" NavigateUrl="Report.aspx">Report</asp:HyperLink>

            </div>

        </div>

    </form>

</body>
</html>
