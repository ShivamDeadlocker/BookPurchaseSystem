<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="Reports" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div style="display: flex; justify-content: center;">
                <br />
                <h1>Inogic Book Store Reports Wizard</h1>

            </div>
            <br />
            <div style="display: flex; justify-content: center;">
                <asp:HyperLink ID="Home" runat="server" NavigateUrl="Home.aspx">Home</asp:HyperLink>&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HomePage" runat="server" NavigateUrl="Inventory.aspx">Inventory</asp:HyperLink>&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="Customer" runat="server" NavigateUrl="Customer.aspx">Customer</asp:HyperLink>&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="Order" runat="server" NavigateUrl="Order.aspx">Order</asp:HyperLink>
            </div>
        </div>
        <br />
        <br />
        <div>
            Select Book Id: &nbsp;
                        <asp:DropDownList ID="ddl_BookId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_BookId_SelectedIndexChanged"></asp:DropDownList>
            <br />
            <br />
            <div style="display: flex; justify-content: center;">
                <asp:GridView ID="Grid_Books" runat="server"></asp:GridView>
            </div>
            <br />
            <br />
            Select Customer Id: &nbsp;
                        <asp:DropDownList ID="ddl_CustId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_CustId_SelectedIndexChanged"></asp:DropDownList>
            <br />
            <br />
            <div style="display: flex; justify-content: center;">
                <asp:GridView ID="Grid_Customer" runat="server"></asp:GridView>
            </div>
            <br />
            <br />
            Select Bill Id: &nbsp;
                        <asp:DropDownList ID="ddl_BillId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_BillId_SelectedIndexChanged"></asp:DropDownList>
            <br />
            <br />
            <div style="display: flex; justify-content: center;">
                <asp:GridView ID="Grid_Bill" runat="server"></asp:GridView>
            </div>
            <br />
            <br />
        </div>
    </form>
</body>
</html>--%>

<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="Reports" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Reports</title>
</head>

<body style="font-family: Arial;">

    <form id="form1" runat="server">

        <div>

            <div style="display: flex; justify-content: center;">
                <h1>Inogic Book Store Reports</h1>
            </div>

            <br />

            <div style="display: flex; justify-content: center; gap: 40px; font-size: 20px;">
                <asp:HyperLink ID="Home" runat="server" NavigateUrl="Home.aspx">Home</asp:HyperLink>
                <asp:HyperLink ID="Inventory" runat="server" NavigateUrl="Inventory.aspx">Inventory</asp:HyperLink>
                <asp:HyperLink ID="Customer" runat="server" NavigateUrl="Customer.aspx">Customer</asp:HyperLink>
                <asp:HyperLink ID="Order" runat="server" NavigateUrl="Order.aspx">Order</asp:HyperLink>
            </div>

            <br />
            <br />

            <div style="display: flex; justify-content: center;">

                <table style="border: 1px solid #aaa; border-radius: 8px; padding: 25px; width: 300px;">

                    <tr>
                        <td style="padding: 12px; text-align: center; font-size: 18px;">
                            <asp:HyperLink ID="BookReport" runat="server" NavigateUrl="BookReport.aspx">
View Book Report
                            </asp:HyperLink>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 12px; text-align: center; font-size: 18px;">
                            <asp:HyperLink ID="CustomerReport" runat="server" NavigateUrl="CustomerReport.aspx">
View Customer Report
                            </asp:HyperLink>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 12px; text-align: center; font-size: 18px;">
                            <asp:HyperLink ID="BillReport" runat="server" NavigateUrl="BillReport.aspx">
View Bill Report
                            </asp:HyperLink>
                        </td>
                    </tr>

                </table>

            </div>

        </div>

    </form>

</body>
</html>
