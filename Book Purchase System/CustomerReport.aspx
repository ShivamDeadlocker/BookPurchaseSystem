<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomerReport.aspx.cs" Inherits="CustomerReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <!-- Page Title -->
            <div style="display: flex; justify-content: center;">
                <h1>Inogic Customers Report Wizard</h1>
            </div>

            <br />

            <!-- Navigation Links -->
            <div style="display: flex; justify-content: center; gap: 40px; font-size: 20px;">
                <asp:HyperLink ID="BookReportHome" runat="server" NavigateUrl="Home.aspx">Home</asp:HyperLink>
                <asp:HyperLink ID="BookRepoCustomer" runat="server" NavigateUrl="Customer.aspx">Inventory</asp:HyperLink>
                <asp:HyperLink ID="BookReporReport" runat="server" NavigateUrl="Report.aspx">Report</asp:HyperLink>
            </div>

            <br />
            <br />

            <!-- Dropdown Section -->
            <div style="display: flex; justify-content: center;">

                <table style="border: 1px solid #aaa; border-radius: 8px; padding: 20px;">
                    <tr>
                        <td style="padding: 10px;">Select Customer ID :</td>

                        <td style="padding: 10px;">
                            <asp:DropDownList
                                ID="ddl_CustId"
                                runat="server"
                                AutoPostBack="True"
                                OnSelectedIndexChanged="ddl_CustID_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>

                    </tr>
                </table>

            </div>

            <br />
            <br />

            <!-- GridView Section -->
            <div style="display: flex; justify-content: center;">

                <div style="border: 1px solid #aaa; border-radius: 8px; padding: 15px;">

                    <h3 style="text-align: center;">Customer Details</h3>

                    <asp:GridView ID="Grid_Customer" runat="server"></asp:GridView>

                </div>

            </div>

            <br />
            <br />

        </div>
    </form>
</body>
</html>
