<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Order.aspx.cs" Inherits="Order" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order</title>
</head>

<body style="font-family: Arial;">

    <form id="form1" runat="server">

        <div>

            <div style="display: flex; justify-content: center;">
                <h1>Inogic Book Purchase</h1>
            </div>

            <br />

            <div style="display: flex; justify-content: center; gap: 40px; font-size: 20px;">
                <asp:HyperLink ID="OrderHome" runat="server" NavigateUrl="Home.aspx">Home</asp:HyperLink>
                <asp:HyperLink ID="OrderPage" runat="server" NavigateUrl="Inventory.aspx">Inventory</asp:HyperLink>
                <asp:HyperLink ID="Customer" runat="server" NavigateUrl="Customer.aspx">Customer</asp:HyperLink>
                <asp:HyperLink ID="Report" runat="server" NavigateUrl="Report.aspx">Report</asp:HyperLink>
            </div>

            <br />
            <br />

            <div style="display: flex; justify-content: center;">

                <table style="border: 1px solid #aaa; border-radius: 8px; padding: 20px;">

<%--                    <tr>
                        <td style="padding: 10px;">Bill ID :</td>
                        <td style="padding: 10px;">
                            <asp:DropDownList ID="ddl_BillId" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="ddl_BillId_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                    </tr>--%>

                    <tr>
                        <td style="padding: 10px;">Mobile Number :</td>
                        <td style="padding: 10px;">
                            <asp:DropDownList ID="ddl_MobileNumber" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_MobileNumber_SelectedIndexChanged"></asp:DropDownList>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Product Name :</td>
                        <td style="padding: 10px;">
                            <asp:DropDownList ID="ddl_ProductName" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="ddl_ProductName_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Book Quantity :</td>
                        <td style="padding: 10px;">
                            <asp:TextBox ID="txt_Quantity" runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Unit Price :</td>
                        <td style="padding: 10px;">
                            <asp:Label ID="lbl_UPrice" runat="server"></asp:Label>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Total Price :</td>
                        <td style="padding: 10px;">
                            <asp:Label ID="lbl_TPrice" runat="server"></asp:Label>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px; vertical-align: top;">Operations :</td>
                        <td style="padding: 10px;">

<%--                            <asp:Button ID="btn_Add" runat="server" Text="Add" OnClick="btn_Add_Click" />
                            &nbsp;--%>
                            <asp:Button ID="btn_Generate" runat="server" Text="Generate Bill" OnClick="btn_Generate_Click" />

                        </td>

                        <td style="padding: 10px; vertical-align: top;">Operation Message :
                            <br />
                            <asp:Label ID="lbl_Msg" runat="server"></asp:Label>

                            <br />
                            <br />

                            <asp:Button ID="btn_ResetMsg" runat="server" Text="Reset"
                                OnClick="btn_ResetMsg_Click" />

                        </td>

                    </tr>

                </table>

            </div>

            <br />
            <br />

            <div style="display: flex; justify-content: center;">
                <h3>Your Generated Bill Information</h3>
            </div>

            <br />

            <div id="div_BillGeneration" runat="server" style="display: flex; justify-content: center;">

                <asp:Table ID="tbl_Bill" runat="server"
                    Style="border: 1px solid #aaa; border-radius: 8px; padding: 15px;">

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Bill ID :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bid" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Customer Name :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bname" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Mobile Number :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bnumber" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Product Name :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bprod" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Total Quantity :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bqty" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Unit Price :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Bup" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                    <asp:TableRow>
                        <asp:TableCell Style="padding: 8px;">Total Price :</asp:TableCell>
                        <asp:TableCell Style="padding: 8px;">
                            <asp:Label ID="lbl_Btp" runat="server"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>

                </asp:Table>

            </div>

        </div>

    </form>

</body>
</html>
